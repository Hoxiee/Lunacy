using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using FishNet.Connection;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using Game.Scripts.Runtime.Gameplay.Camera;
using Game.Scripts.Runtime.Gameplay.Units.Character;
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
        #region Serialized

        [field: SyncVar(OnChange = nameof(OnNameChanged))]
        [field: SerializeField]
        public string Name { get; private set; }
        
        [field: SerializeField]
        public List<string> AvailableCharacters { get; private set; } = new();
        
        #endregion
        
        #region Properties & Fields
        
        [ShowInInspector, ReadOnly]
        public CharacterUnit CurrentCharacter { get; private set; }
        
        public PlayerInput Input { get; private set; } = null;
        
        public event Action<CharacterUnit> CharacterChanged;
        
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
            StopCoroutine(nameof(Routine_ChangeCharacterTemporarily));
        }
        
        #endregion
        
        #region Network Callbacks
        
        [Server]
        public override void OnSpawnServer(NetworkConnection connection)
        {
            base.OnSpawnServer(connection);
            
            if (base.IsServerOnly)
            {
                name = $"Player [client_id={connection.ClientId.ToString()}]";
            }
            
            Name = $"Player {connection.ClientId.ToString()}";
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
                base.OwnerId.ToString(),
                base.IsOwner ? "owner" : "remote");
        }
        
        #endregion
        
        #region Public API

        [Client(RequireOwnership = true)]
        public void RequestNameChange(string newName)
        {
            if (string.IsNullOrEmpty(newName) || newName.Length < 3) return;
            
            Server_ChangeName(newName);
        }

        [Client(RequireOwnership = true)]
        public void RequestCharacterChange(string id, bool onlyAvailable = true)
        {
            id = id.ToLower();

            if (string.IsNullOrEmpty(id)) return;
            if (CurrentCharacter && CurrentCharacter.Id == id) return;
            if (onlyAvailable && !AvailableCharacters.Contains(id)) return;

            if (CurrentCharacter)
            {
                var position = (Vector2) CurrentCharacter.Container.localPosition;
                var direction = CurrentCharacter.Direction;
                
                CurrentCharacter.gameObject.SetActive(false);
                
                Server_DespawnCharacter(base.Owner);
                Server_SpawnCharacter(id, position, direction, base.Owner);
            }
            else
            {
                Server_SpawnCharacter(id, connection: base.Owner);
            }
        }
        
        [Client(RequireOwnership = true)]
        public void RequestTemporarilyCharacterChange(string id, float time, bool onlyAvailable = true)
        {
            if (string.IsNullOrEmpty(id)) return;
            if (!CurrentCharacter || CurrentCharacter.Id == id) return;
            if (onlyAvailable && !AvailableCharacters.Contains(id)) return;

            StartCoroutine(Routine_ChangeCharacterTemporarily(id, time));
        }
        
        #endregion
        
        #region Private API
        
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
        
        [Client(RequireOwnership = true)]
        private void SetPlayerInputOnce(InputActionAsset inputAsset)
        {
            if (Input) return;

            Input = gameObject.AddComponent<PlayerInput>();
            
            Input.actions = inputAsset;
            Input.defaultActionMap = "Player";
            
            Input.ActivateInput();
        }
        
        [Client(RequireOwnership = true)]
        private void OpenCharacterSelectionMenu()
        {
            var menu = (CharacterSelectionMenu) _menuViewer.ShowWithoutCaching(_menuViewer.GetMenu<CharacterSelectionMenu>());

            if (menu) menu.SelectPlayer(this);
        }
        
        [Client(RequireOwnership = true)]
        private IEnumerator Routine_ChangeCharacterTemporarily(string id, float time, bool onlyAvailable = true)
        {
            var previousCharacter = CurrentCharacter.Id;
            
            RequestCharacterChange(id, onlyAvailable);
            
            yield return new WaitForSeconds(time);
            
            RequestCharacterChange(previousCharacter, onlyAvailable);
        }

        #endregion
        
        #region RPC

        [Server]
        [ServerRpc]
        private void Server_ChangeName(string newName)
        {
            Name = newName;
        }

        [Server]
        [ServerRpc]
        private void Server_SpawnCharacter(string newCharacterId, Vector2 position = new Vector2(), 
            CharacterUnit.CharacterDirection direction = CharacterUnit.CharacterDirection.Right, 
            NetworkConnection connection = null)
        {
            if (connection == null) return;
            if (!_characters.Contains(newCharacterId)) return;
            
            CurrentCharacter = Instantiate(_characters.GetCharacterById(newCharacterId), transform);
            
            CurrentCharacter.transform.localPosition = position;
            CurrentCharacter.Flip(direction);
            
            ServerManager.Spawn(CurrentCharacter.gameObject, connection);
            
            Observers_FetchCharacter();
            Target_SetupCharacter(connection);
        }
        
        [Server]
        [ServerRpc]
        private void Server_DespawnCharacter(NetworkConnection connection = null)
        {
            if (connection == null) return;
            
            ServerManager.Despawn(CurrentCharacter.gameObject);
            CurrentCharacter = null;
        }
        
        [Client]
        [ObserversRpc(BufferLast = true)]
        private void Observers_FetchCharacter()
        {
            CurrentCharacter = GetComponentInChildren<CharacterUnit>(false);
        }
        
        [Client]
        [TargetRpc]
        private void Target_SetupCharacter(NetworkConnection connection)
        {
            if (_camera) _camera.ChangeTarget(CurrentCharacter.Container);
            
            CharacterChanged?.Invoke(CurrentCharacter);
        }
        
        #endregion
        
        #region SyncVar OnChange
        
        private void OnNameChanged(string prev, string next, bool asServer)
        {
            if (asServer) return;
            
            
        }
        
        #endregion
        
        #region Setupэ

        [Client(RequireOwnership = true)]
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