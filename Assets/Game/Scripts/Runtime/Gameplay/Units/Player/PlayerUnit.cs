using System;
using System.Collections.Generic;
using System.Linq;
using Lunacy.Gameplay.Units.Player.Characters;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

namespace Lunacy.Gameplay.Units.Player
{
    [RequireComponent(typeof(PlayerInput))]
    public sealed class PlayerUnit : Unit
    {
        [ShowInInspector, ReadOnly]
        public CharacterBehaviour CurrentCharacter { get; private set; }

        [field: SerializeField]
        public List<string> AvailableCharacters { get; private set; } = new();

        public event Action<CharacterBehaviour> CharacterChanged;

        private PlayerInput _input;
        private CharactersData _characters;
        
        private CharacterBehaviour.Factory _characterFactory;

        private void Awake()
        {
            _input = GetComponent<PlayerInput>();
            
            LoadPlayerData();
        }

        [Inject]
        public void Construct(CharacterBehaviour.Factory characterFactory, CharactersData characters)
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

        public void LoadPlayerData()
        {
            // TODO: Write normal data loading system
            AvailableCharacters = _characters.AllCharacters.Select(x => x.ID).ToList();
        }

        public bool ChangeCharacter(string id)
        {
            id = id.ToLower();

            if (string.IsNullOrEmpty(id) || !AvailableCharacters.Contains(id)) return false;

            var character = _characters.GetCharacterById(id);

            if (character == null) return false;

            CurrentCharacter = CurrentCharacter != null
                ? _characterFactory.Create(character, CurrentCharacter.transform, transform, _input)
                : _characterFactory.Create(character, transform, _input);

            CharacterChanged?.Invoke(CurrentCharacter);

            return true;
        }

        // ReSharper disable once ClassNeverInstantiated.Global
        public sealed class Factory
        {
            private readonly DiContainer _diContainer;
            private readonly PlayerUnit _playerUnitPrefab;

            public Factory(DiContainer diContainer, PlayerUnit playerUnitPrefab)
            {
                _diContainer = diContainer;
                _playerUnitPrefab = playerUnitPrefab;
            }

            public PlayerUnit Create(Vector2 at)
            {
                return _diContainer.InstantiatePrefabForComponent<PlayerUnit>(
                    _playerUnitPrefab, at, Quaternion.identity, null);
            }
        }
    }
}
