using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using FishNet.Object;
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
        [ShowInInspector, ReadOnly]
        public CharacterBehaviour CurrentCharacter { get; private set; }

        [field: SerializeField]
        public List<string> AvailableCharacters { get; private set; } = new();

        public event Action<CharacterBehaviour> CharacterChanged;
        
        private bool _constructed = false;

        private CharactersHolder _characters;
        private CameraFollowing _camera;
        private InputActionAsset _inputAsset;
        private MenuViewer _menuViewer;

        private PlayerInput _input;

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

            _constructed = true;
        }

        public override void OnStartClient()
        {
            base.OnStartClient();

            if (!_constructed)
            {
                FindObjectOfType<SceneContext>().Container.InjectGameObject(gameObject);

                LoadPlayerData();
                
                if (!_constructed) return;
            }
            
            if (base.IsOwner)
            {
                SetCameraOnce(_camera);
                SetPlayerInputOnce(_inputAsset);
                
                var menu = (CharacterSelectionMenu) _menuViewer
                    .ShowWithoutCaching(_menuViewer.GetMenu<CharacterSelectionMenu>());
                
                menu.SelectPlayer(this);
                
                name = $"Player [id={base.OwnerId}, conn=owner]";
            }
            else
            {
                name = $"Player [id={base.OwnerId}, conn=remote]";
            }

            CharacterChanged += character =>
            {
                base.Spawn(character.gameObject, base.Owner);
            };
        }

        [ServerRpc(RequireOwnership = true)]
        public void RpcChangeCharacter(string id, bool onlyAvailable = true)
        {
            if (!base.IsOwner) return;

            id = id.ToLower();

            if (string.IsNullOrEmpty(id)) return;
            if (!_characters.Contains(id)) return;
            if (onlyAvailable && !AvailableCharacters.Contains(id)) return;

            CharacterBehaviour previousCharacter = null;
            if (CurrentCharacter)
            {
                if (CurrentCharacter.Id == id) return;
                
                previousCharacter = CurrentCharacter;
                
                Destroy(CurrentCharacter.gameObject);
            }

            var newCharacter = _characters.GetCharacterById(id);

            CurrentCharacter = previousCharacter
                ? Instantiate(newCharacter, previousCharacter.Container.localPosition, previousCharacter.Container.rotation, 
                    transform)
                : Instantiate(newCharacter, transform.localPosition, Quaternion.identity, transform);

            Debug.Log($"CHANGE CHARACTER: [owner={base.OwnerId}, server={base.IsServer}, client={base.IsClient}]");
            
            // base.Spawn(CurrentCharacter.gameObject, base.Owner);

            if (_camera)
            {
                _camera.ChangeTarget(CurrentCharacter.Container);
            }

            CharacterChanged?.Invoke(CurrentCharacter);
        }

        [ServerRpc(RequireOwnership = true)]
        public void RpcChangeCharacterTemporary(string id, float time, bool onlyAvailable = true)
        {
            if (!base.IsOwner) return;
            
            if (string.IsNullOrEmpty(id)) return;
            if (!CurrentCharacter || CurrentCharacter.Id == id) return;
            if (!_characters.Contains(id)) return;
            if (onlyAvailable && !AvailableCharacters.Contains(id)) return;
            
            StartCoroutine(ChangeCharacterTemporaryRoutine(id, time));
        }

        private void LoadPlayerData()
        {
            // TODO: Write normal data loading system
            AvailableCharacters.AddRange(_characters.AllCharacters.Select(x => x.Id));
        }

        private void SetCameraOnce(CameraFollowing cameraFollowing)
        {
            if (!base.IsOwner) return;

            if (_camera) return;
            
            _camera = cameraFollowing;
        }

        private void SetPlayerInputOnce(InputActionAsset inputAsset)
        {
            if (!base.IsOwner) return;
            
            if (_input) return;

            _input = gameObject.AddComponent<PlayerInput>();
            
            _input.actions = inputAsset;
            _input.defaultActionMap = "Player";
            
            _input.ActivateInput();
        }

        private IEnumerator ChangeCharacterTemporaryRoutine(string id, float time)
        {
            var previousCharacter = CurrentCharacter.Id;

            RpcChangeCharacter(id);
            
            yield return new WaitForSeconds(time);

            RpcChangeCharacter(previousCharacter);
        }
    }
}
