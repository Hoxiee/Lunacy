using System;
using System.Collections.Generic;
using System.Linq;
using FishNet;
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

        private void Awake()
        {
            LoadPlayerData();
        }
        
        

        [Inject]
        public void Construct(ICharacterFactory characterFactory, CharactersData characters)
        {
            _characterFactory = characterFactory;
            _characters = characters;
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.V))
            {
                ChangeCharacter("test_id");
            }
        }

        public void SetCamera(CameraFollowing cameraFollowing)
        {
            if (_camera != null) return;
            
            _camera = cameraFollowing;
        }

        public void SetPlayerInput(InputActionAsset inputAsset)
        {
            if (_input != null) return;

            var input = gameObject.AddComponent<PlayerInput>();
            input.actions = inputAsset;
            input.defaultActionMap = "Player";

            _input = input;
            
            _input.ActivateInput();
        }

        public void LoadPlayerData()
        {
            // if (!isLocalPlayer) return;
            
            // TODO: Write normal data loading system
            AvailableCharacters = _characters.AllCharacters.Select(x => x.ID).ToList();
        }

        public bool ChangeCharacter(string id)
        {
            id = id.ToLower();

            if (string.IsNullOrEmpty(id) || !AvailableCharacters.Contains(id)) return false;

            var character = _characters.GetCharacterById(id);

            if (character == null) return false;

            var cachedCurrentCharacter = CurrentCharacter;

            if (CurrentCharacter != null) Destroy(CurrentCharacter.gameObject);

            CurrentCharacter = cachedCurrentCharacter != null
                ? _characterFactory.Create(
                    character, cachedCurrentCharacter.transform.position, cachedCurrentCharacter.transform.rotation,
                    transform, _input)
                : _characterFactory.Create(
                    character, _spawnPoint, Quaternion.identity, transform, _input);

            if (_camera != null)
            {
                _camera.ChangeTarget(CurrentCharacter.transform);
            }

            CharacterChanged?.Invoke(CurrentCharacter);

            return true;
        }
    }
}
