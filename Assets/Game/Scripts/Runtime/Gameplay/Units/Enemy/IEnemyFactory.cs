using UnityEngine;

namespace Game.Scripts.Runtime.Gameplay.Units.Enemy
{
    public interface IEnemyFactory
    {
        public EnemyUnit Create(EnemyUnit enemyPrefab, Vector2 at);
    }
}
