using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using FishNet.Connection;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using Game.Scripts.Runtime.Gameplay.Camera;
using Game.Scripts.Runtime.Gameplay.Units.Player.Characters;
using Game.Scripts.Runtime.UI.Menus.Character;
using Kato.MenuManagement;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

namespace Game.Scripts.Runtime.Gameplay.Units.Player
{
    public sealed class PlayerUnit : Unit
    {
        #region Properties & Fields

        [field: SerializeField] [field: SyncVar]
        public string Name { get; private set; }
        
        [field: SerializeField]
        public List<string> AvailableCharacters { get; private set; } = new();

        [ShowInInspector, ReadOnly]
        public CharacterBehaviour CurrentCharacter { get; private set; }

        // public CharacterBehaviour[] CharactersPool { get; private set; } = new CharacterBehaviour[2];

        public PlayerInput Input { get; private set; } = null;
        
        public event Action<CharacterBehaviour> CharacterChanged;

        private CharactersHolder _characters;
        private CameraFollowing _camera;
        private InputActionAsset _inputAsset;
        private MenuViewer _menuViewer;
        
        #endregion
        
        #region Injectors
        
        [Inject]
        public void Construct(CharactersHolder characters)
        {
            _characters = characters;
        }
        
        [Inject]
        public void Construct(MenuViewer menuViewer, InputActionAsset inputAsset, CameraFollowing cameraFollowing)
        {
            _menuViewer = menuViewer;
            _inputAsset = inputAsset;
            _camera = cameraFollowing;
        }
        
        #endregion
        
        #region Unity Callbacks
        
        private void Awake()
        {
            FindObjectOfType<SceneContext>().Container.InjectGameObject(gameObject);
        }
        
        private void OnDestroy()
        {
            StopCoroutine(nameof(ChangeCharacterTemporarilyRoutine));
        }
        
        #endregion
        
        #region Network Callbacks
        
        [Server]
        public override void OnSpawnServer(NetworkConnection connection)
        {
            base.OnSpawnServer(connection);
            
            if (base.IsServerOnly)
            {
                name = $"Player [client_id={connection.ClientId}]";
            }
            
            Name = $"Player {connection.ClientId}";
        }
        
        [Client]
        public override void OnStartClient()
        {
            base.OnStartClient();
            
            if (base.IsOwner)
            {
                SetupWithOwner();
            }
            else
            {
                SetupWithoutOwner();
            }
            
            name = string.Format("Player [id={0}, conn={1}]",
                base.OwnerId,
                base.IsHost ? "host" : base.IsOwner ? "owner" : "remote");
        }
        
        #endregion
        
        #region Client
        
        [Client]
        public void RequestCharacterChange(string id, bool onlyAvailable = true)
        {
            if (!base.IsOwner) return;

            id = id.ToLower();

            if (string.IsNullOrEmpty(id)) return;
            if (CurrentCharacter && CurrentCharacter.Id == id) return;
            if (onlyAvailable && !AvailableCharacters.Contains(id)) return;

            if (CurrentCharacter)
            {
                var position = (Vector2) CurrentCharacter.Container.localPosition;
                var direction = CurrentCharacter.Direction;
                
                CurrentCharacter.gameObject.SetActive(false);
                
                ServerRpcDespawnCharacter(base.Owner);
                ServerRpcSpawnCharacter(id, position, direction, base.Owner);
            }
            else
            {
                ServerRpcSpawnCharacter(id, connection: base.Owner);
            }
        }
        
        [Client]
        public void RequestTemporarilyCharacterChange(string id, float time, bool onlyAvailable = true)
        {
            if (!base.IsOwner) return;

            if (string.IsNullOrEmpty(id)) return;
            if (!CurrentCharacter || CurrentCharacter.Id == id) return;
            if (onlyAvailable && !AvailableCharacters.Contains(id)) return;

            StartCoroutine(ChangeCharacterTemporarilyRoutine(id, time));
        }
        
        [Client]
        private void SetPlayerInputOnce(InputActionAsset inputAsset)
        {
            if (!base.IsOwner) return;
            
            if (Input) return;

            Input = gameObject.AddComponent<PlayerInput>();
            
            Input.actions = inputAsset;
            Input.defaultActionMap = "Player";
            
            Input.ActivateInput();
        }
        
        [Client]
        private void OpenCharacterSelectionMenu()
        {
            if (!base.IsOwner) return;
            
            var menu = _menuViewer.ShowWithoutCaching(_menuViewer.GetMenu<CharacterSelectionMenu>()) 
                as CharacterSelectionMenu;

            if (menu) menu.SelectPlayer(this);
        }
        
        [Client]
        private IEnumerator ChangeCharacterTemporarilyRoutine(string id, float time, bool onlyAvailable = true)
        {
            var previousCharacter = CurrentCharacter.Id;
            
            RequestCharacterChange(id, onlyAvailable);
            
            yield return new WaitForSeconds(time);
            
            RequestCharacterChange(previousCharacter, onlyAvailable);
        }

        #endregion
        
        #region Shared
        
        // TODO: Write normal data loading system
        private void LoadPlayerData()
        {
            if (base.IsOwner)
            {
                AvailableCharacters.AddRange(_characters.AllCharacters.Select(x => x.Id));
            }
            else
            {
                AvailableCharacters.AddRange(_characters.AllCharacters.Select(x => x.Id));
            }
        }

        #endregion
        
        #region RPC
        
        [Server]
        [ServerRpc]
        private void ServerRpcSpawnCharacter(string newCharacterId, 
            Vector2 position = new Vector2(), 
            CharacterBehaviour.CharacterDirection direction = CharacterBehaviour.CharacterDirection.Right, 
            NetworkConnection connection = null)
        {
            if (connection == null) return;
            if (!_characters.Contains(newCharacterId)) return;
            
            CurrentCharacter = Instantiate(_characters.GetCharacterById(newCharacterId), transform);
            
            CurrentCharacter.transform.localPosition = position;
            CurrentCharacter.Flip(direction);
            
            ServerManager.Spawn(CurrentCharacter.gameObject, connection);
            
            RpcFetchCharacter();
            RpcSetupCharacter(connection);
        }
        
        [Server]
        [ServerRpc]
        private void ServerRpcDespawnCharacter(NetworkConnection connection = null)
        {
            if (connection == null) return;
            
            ServerManager.Despawn(CurrentCharacter.gameObject);
            CurrentCharacter = null;
        }
        
        [Client]
        [ObserversRpc(BufferLast = true)]
        private void RpcFetchCharacter()
        {
            CurrentCharacter = GetComponentInChildren<CharacterBehaviour>(false);
        }
        
        [Client]
        [TargetRpc]
        private void RpcSetupCharacter(NetworkConnection connection)
        {
            Debug.Log($"[TARGET RPC][RPC SETUP CHARACTER]");
            
            if (_camera) _camera.ChangeTarget(CurrentCharacter.Container);
            
            CharacterChanged?.Invoke(CurrentCharacter);
        }
        
        #endregion
        
        #region Setup
        
        [Client]
        private void SetupWithOwner()
        {
            LoadPlayerData();
            
            SetPlayerInputOnce(_inputAsset);
            
            if (!CurrentCharacter)
            {
                OpenCharacterSelectionMenu();
            }
        }
        
        private void SetupWithoutOwner()
        {
            if (Input && TryGetComponent(out PlayerInput input))
            {
                Input.DeactivateInput();
                Input = null;
                Destroy(input);
            }
        }
        
        #endregion
    }
}

// ⣿⣿⣿⣿⡟⠛⠁⠄⠄⠄⠄⢀⣀⣀⠄⠄⠄⠄⣤⣽⣿⣿⣿⣿⣿⣿⣿⣿ \\
// ⣿⣿⣿⡋⠁⠄⠄⠄⣠⣶⣾⣿⣿⣿⣿⠄⢦⡄⠐⠬⠛⢿⣿⣿⣿⣿⣿⣿ \\
// ⣿⡿⠇⠁⠄⠄⣠⣾⣿⣿⡿⠟⠋⠁⠄⠄⠈⠁⠄⠄⠄⠄⠙⢿⣿⣿⣿⣿ \\
// ⣿⠃⠄⠄⠄⠘⣿⣿⣿⣿⢀⣠⠄⠄⠄⠄⣰⣶⣀⠄⠄⠄⠄⠸⣿⣿⣿⣿ \\
// ⣏⠄⠄⠄⠄⠄⣿⣿⣿⡿⢟⣁⠄⣀⣠⣴⣿⣿⠿⠷⠶⠒⠄⠄⢹⣿⣿⣿ \\
// ⡏⠄⠄⠄⠄⢰⣿⣿⣿⣿⣿⣿⣿⣿⡟⠄⠛⠁⠄⠄⠄⠄⠄⠄⢠⣿⣿⣿ \\
// ⡇⠄⠄⠄⠄⠈⢿⣿⣿⣿⣿⣿⣿⣿⡇⠄⣼⣿⠇⠘⠄⠁⠄⠄⠄⢻⣿⣿ \\
// ⣇⠄⠄⠄⠄⠄⠸⢿⣿⣿⣿⣿⣿⣿⠁⠸⠟⠁⣠⣤⣤⣶⣤⠄⠄⠄⢻⣿ \\
// ⣿⡄⠄⡤⢤⣤⡀⠈⣿⣿⣿⣿⣿⣿⡆⠄⠄⠘⠋⠁⠄⠄⠈⠄⠄⠄⢸⣿ \\
// ⣿⣿⡜⢰⡾⢻⣧⣰⣿⣿⣿⣿⣿⣿⣷⠄⣼⣷⣶⣶⡆⠄⠄⠄⠄⠄⠄⣿ \\
// ⣿⣿⣧⢸⠄⣼⣿⣿⣿⣿⣿⣿⣿⣿⣿⣷⣿⣿⣿⣿⠄⠄⠄⠄⠄⠄⠄⣿ \\
// ⣿⣿⣿⣿⡿⢿⡟⠉⢻⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣷⠄⠄⢀⡀⠄⠘⣿ \\
// ⣿⣿⣿⣿⣿⣆⢻⣶⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⡿⠟⠋⠄⠄⠈⠁⠄⠄⣿ \\
// ⣿⣿⣿⣿⣿⣿⡆⢻⣿⣿⣿⣿⣿⣿⡿⠛⠛⠛⠃⠄⠄⠄⠄⠄⠄⠄⢀⣿ \\
// ⣿⣿⣿⣿⣿⣿⣿⣆⣻⣿⣿⣿⣿⣿⣷⠄⠄⠄⠄⠄⠄⠄⠄⠄⠄⠄⢸⣿ \\