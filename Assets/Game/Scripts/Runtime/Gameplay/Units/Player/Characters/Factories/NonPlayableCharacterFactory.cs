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

        public CharacterBehaviour Create(CharacterBehaviour characterPrefab, Vector3 position, Quaternion rotation,
            Transform parent, PlayerInput input = null)
        {
            var character = _diContainer.InstantiatePrefabForComponent<CharacterBehaviour>(
                characterPrefab, position, rotation, parent);

            if (NetworkManager.singleton != null && NetworkManager.singleton.isNetworkActive)
            {
                NetworkServer.Spawn(character.gameObject);
            }
            
            return character;
        }

        public CharacterBehaviour Create(CharacterBehaviour characterPrefab, Transform parent, 
            PlayerInput input = null)
        {
            return Create(characterPrefab, Vector3.zero, Quaternion.identity, parent, input);
        }
    }
}