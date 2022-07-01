using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using FishNet.Connection;
using Game.Scripts.Runtime.Gameplay.Camera;
using Game.Scripts.Runtime.Gameplay.Units.Player.Characters;
using Game.Scripts.Runtime.Gameplay.Units.Player.Characters.Factories;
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

        public bool IsInitialized => _camera && _inputAsset;
        
        public event Action<CharacterBehaviour> CharacterChanged;

        private Vector2 _spawnPoint;
        private CharactersHolder _characters;
        private ICharacterFactory _characterFactory;
        
        private CameraFollowing _camera;
        private InputActionAsset _inputAsset;

        private PlayerInput _input;

        [Inject]
        public void Construct(ICharacterFactory characterFactory, CharactersHolder characters)
        {
            _characterFactory = characterFactory;
            _characters = characters;
        }

        public void Initialize(CameraFollowing cameraFollowing, InputActionAsset inputAsset)
        {
            LoadPlayerData();
            
            _camera = cameraFollowing;
            _inputAsset = inputAsset;
        }

        public override void OnStartClient()
        {
            base.OnStartClient();
            
            Debug.LogWarning($"[NET] PlayerUnit_IsOwner={base.IsOwner}");

            SetCameraOnce(_camera);
            SetPlayerInputOnce(_inputAsset);

            name = $"Player [id={base.OwnerId}]";
        }

        public bool ChangeCharacter(string id, bool onlyAvailable = true)
        {
            if (!base.IsOwner) return false;

            id = id.ToLower();

            if (string.IsNullOrEmpty(id)) return false;
            if (!_characters.Contains(id)) return false;
            if (onlyAvailable && !AvailableCharacters.Contains(id)) return false;

            CharacterBehaviour previousCharacter = null;
            if (CurrentCharacter)
            {
                if (CurrentCharacter.Id == id) return false;
                
                previousCharacter = CurrentCharacter;
                
                Destroy(CurrentCharacter.gameObject);
            }

            var newCharacter = _characters.GetCharacterById(id);

            CurrentCharacter = previousCharacter
                ? _characterFactory.Create(
                    newCharacter, previousCharacter.Container.position, previousCharacter.Container.rotation, transform, _input)
                : _characterFactory.Create(
                    newCharacter, _spawnPoint, Quaternion.identity, transform, _input);

            base.Spawn(CurrentCharacter.gameObject, LocalConnection);

            if (_camera)
            {
                _camera.ChangeTarget(CurrentCharacter.Container);
            }

            CharacterChanged?.Invoke(CurrentCharacter);

            return true;
        }

        public bool ChangeCharacterTemporary(string id, float time, bool onlyAvailable = true)
        {
            if (!base.IsOwner) return false;
            
            if (string.IsNullOrEmpty(id)) return false;
            if (!CurrentCharacter || CurrentCharacter.Id == id) return false;
            if (!_characters.Contains(id)) return false;
            if (onlyAvailable && !AvailableCharacters.Contains(id)) return false;
            
            StartCoroutine(ChangeCharacterTemporaryRoutine(id, time));

            return true;
        }

        private void LoadPlayerData()
        {
            // if (!base.IsOwner) return;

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

            ChangeCharacter(id);
            
            yield return new WaitForSeconds(time);

            ChangeCharacter(previousCharacter);
        }
    }
}
