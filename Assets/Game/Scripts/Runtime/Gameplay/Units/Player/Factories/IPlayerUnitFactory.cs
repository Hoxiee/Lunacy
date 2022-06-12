using UnityEngine;

namespace Lunacy.Gameplay.Units.Player.Factories
{
    public interface IPlayerUnitFactory
    {
        public PlayerUnit CreateLocal(Vector2 at);
        public PlayerUnit CreateNetwork(Vector2 at);
    }
}