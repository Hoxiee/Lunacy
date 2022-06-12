using Mirror;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

namespace Lunacy.Gameplay.Units.Player.Characters.Factories
{
    public sealed class NonPlayableCharacterFactory : ICharacterFactory
    {
        private readonly DiContainer _diContainer;

        public NonPlayableCharacterFactory(DiContainer diContainer)
        {
            _diContainer = diContainer;
        }

        public CharacterBehaviour CreateLocal(CharacterBehaviour characterPrefab, Vector3 position, Quaternion rotation,
            Transform parent, PlayerInput input = null)
        {
            var character = _diContainer.InstantiatePrefabForComponent<CharacterBehaviour>(
                characterPrefab, position, rotation, parent);
            
            return character;
        }

        public CharacterBehaviour CreateNetwork(CharacterBehaviour characterPrefab, Vector3 position, Quaternion rotation,
            Transform parent, PlayerInput input = null)
        {
            var character = _diContainer.InstantiatePrefabForComponent<CharacterBehaviour>(
                characterPrefab, position, rotation, parent);
            
            NetworkServer.Spawn(character.gameObject);
            
            return character;
        }

        public CharacterBehaviour CreateLocal(CharacterBehaviour characterPrefab, Transform parent, PlayerInput input = null)
        {
            return CreateLocal(characterPrefab, Vector3.zero, Quaternion.identity, parent, input);
        }

        public CharacterBehaviour CreateNetwork(CharacterBehaviour characterPrefab, Transform parent, PlayerInput input = null)
        {
            return CreateNetwork(characterPrefab, Vector3.zero, Quaternion.identity, parent, input);
        }
    }
}