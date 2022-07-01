using System;
using FishNet;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

namespace Game.Scripts.Runtime.Gameplay.Units.Player.Characters.Factories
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
            if (input == null)
            {
                throw new Exception("PlayableCharacterFactory must have PlayerInput!");
            }

            var character =
                _diContainer.InstantiatePrefabForComponent<CharacterBehaviour>(characterPrefab, position, rotation, parent);

            character.Initialize(input, InstanceFinder.ClientManager.Connection);
            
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