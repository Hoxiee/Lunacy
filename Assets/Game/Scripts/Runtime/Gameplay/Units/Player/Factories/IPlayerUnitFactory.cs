using UnityEngine;

namespace Lunacy.Gameplay.Units.Player.Factories
{
    public interface IPlayerUnitFactory
    {
        public PlayerUnit Create(Vector2 at, bool localPlayer);
    }
}