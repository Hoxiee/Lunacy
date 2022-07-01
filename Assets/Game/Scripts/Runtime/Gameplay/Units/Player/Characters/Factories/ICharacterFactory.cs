using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Scripts.Runtime.Gameplay.Units.Player.Characters.Factories
{
    public interface ICharacterFactory
    {
        public CharacterBehaviour Create(CharacterBehaviour characterPrefab, Vector3 position, Quaternion rotation,
            Transform parent, PlayerInput input);

        public CharacterBehaviour Create(CharacterBehaviour characterPrefab, Transform parent, PlayerInput input);

        public CharacterBehaviour Create(CharacterBehaviour characterPrefab, PlayerInput input);
    }
}