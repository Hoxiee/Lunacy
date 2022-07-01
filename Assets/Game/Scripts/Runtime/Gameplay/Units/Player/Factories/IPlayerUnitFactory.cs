using UnityEngine;

namespace Game.Scripts.Runtime.Gameplay.Units.Player.Factories
{
    public interface IPlayerUnitFactory
    {
        public PlayerUnit Create(Vector2 at);
    }
}