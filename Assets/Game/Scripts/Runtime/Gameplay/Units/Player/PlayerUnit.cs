using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Lunacy.Gameplay.Camera;
using Lunacy.Gameplay.Units.Player.Characters;
using Lunacy.Gameplay.Units.Player.Characters.Factories;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

namespace Lunacy.Gameplay.Units.Player
{
    public sealed class PlayerUnit : Unit
    {
        [ShowInInspector, ReadOnly]
        public CharacterBehaviour CurrentCharacter { get; private set; }

        [field: SerializeField]
        public List<string> AvailableCharacters { get; private set; } = new();

        public event Action<CharacterBehaviour> CharacterChanged;

        private Vector2 _spawnPoint;
        private PlayerInput _input;
        private CameraFollowing _camera;
        private CharactersData _characters;

        private ICharacterFactory _characterFactory;

        [Inject]
        public void Construct(ICharacterFactory characterFactory, CharactersData characters)
        {
            _characterFactory = characterFactory;
            _characters = characters;
        }

        public void Initialize()
        {
            LoadPlayerData();
        }

        public void Initialize(CameraFollowing cameraFollowing, InputActionAsset inputAsset)
        {
            LoadPlayerData();
            SetCamera(cameraFollowing);
            SetPlayerInput(inputAsset);
        }

        public bool ChangeCharacterTemporary(string id, float time, bool onlyAvailable = true)
        {
            if (string.IsNullOrEmpty(id)) return false;
            if (!CurrentCharacter || CurrentCharacter.Id == id) return false;
            if (!_characters.Contains(id)) return false;
            if (onlyAvailable && !AvailableCharacters.Contains(id)) return false;
            
            StartCoroutine(ChangeCharacterTemporaryRoutine(id, time));

            return true;
        }

        public bool ChangeCharacter(string id, bool onlyAvailable = true)
        {
            // if (!base.IsOwner) return false;
            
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

            if (_camera)
            {
                _camera.ChangeTarget(CurrentCharacter.Container);
            }

            CharacterChanged?.Invoke(CurrentCharacter);

            return true;
        }

        private IEnumerator ChangeCharacterTemporaryRoutine(string id, float time)
        {
            var previousCharacter = CurrentCharacter.Id;

            ChangeCharacter(id);
            
            yield return new WaitForSeconds(time);

            ChangeCharacter(previousCharacter);
        }

        private void LoadPlayerData()
        {
            // if (!base.IsOwner) return;
            
            // TODO: Write normal data loading system
            AvailableCharacters.AddRange(_characters.AllCharacters.Select(x => x.Id));
        }

        private void SetCamera(CameraFollowing cameraFollowing)
        {
            // if (!base.IsOwner) return;

            if (_camera != null) return;
            
            _camera = cameraFollowing;
        }

        private void SetPlayerInput(InputActionAsset inputAsset)
        {
            // if (!base.IsOwner) return;
            
            if (_input != null) return;

            var input = gameObject.AddComponent<PlayerInput>();
            input.actions = inputAsset;
            input.defaultActionMap = "Player";

            _input = input;
            
            _input.ActivateInput();
        }
    }
}
