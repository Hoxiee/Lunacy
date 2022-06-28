using System;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;
using Object = UnityEngine.Object;

namespace Lunacy.Gameplay.Units.Player.Characters.Factories
{
    public sealed class PlayableCharacterFactory : ICharacterFactory
    {
        private readonly DiContainer _diContainer;

        public PlayableCharacterFactory(DiContainer diContainer = null)
        {
            _diContainer = diContainer;
        }

        public CharacterBehaviour Create(CharacterBehaviour characterPrefab, Vector3 position, Quaternion rotation,
            Transform parent, PlayerInput input)
        {
            var character = _diContainer != null
                ? _diContainer.InstantiatePrefabForComponent<CharacterBehaviour>(characterPrefab, position, rotation, parent)
                : Object.Instantiate(characterPrefab, position, rotation, parent);

            if (input == null)
            {
                throw new Exception("PlayableCharacterFactory must have PlayerInput!");
            }

            character.Initialize(input);
            
            return character;
        }

        public CharacterBehaviour Create(CharacterBehaviour characterPrefab, Transform parent, PlayerInput input)
        {
            return Create(characterPrefab, Vector3.zero, Quaternion.identity, parent, input);
        }

        public CharacterBehaviour Create(CharacterBehaviour characterPrefab, PlayerInput input)
        {
            return Create(characterPrefab, Vector3.zero, Quaternion.identity, null, input);
        }
    }
}