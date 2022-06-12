using UnityEngine;
using UnityEngine.InputSystem;

namespace Lunacy.Gameplay.Units.Player.Characters.Factories
{
    public interface ICharacterFactory
    {
        public CharacterBehaviour CreateLocal(CharacterBehaviour characterPrefab, Vector3 position,
            Quaternion rotation, Transform parent, PlayerInput input);

        public CharacterBehaviour CreateNetwork(CharacterBehaviour characterPrefab, Vector3 position,
            Quaternion rotation, Transform parent, PlayerInput input);

        public CharacterBehaviour CreateLocal(CharacterBehaviour characterPrefab, Transform parent,
            PlayerInput input);
        
        public CharacterBehaviour CreateNetwork(CharacterBehaviour characterPrefab, Transform parent,
            PlayerInput input);
    }
}