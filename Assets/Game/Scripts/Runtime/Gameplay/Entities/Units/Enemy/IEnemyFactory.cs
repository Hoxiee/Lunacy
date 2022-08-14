using UnityEngine;

namespace Lunacy.Runtime.Gameplay.Entities.Units.Enemy
{
    public interface IEnemyFactory
    {
        public EnemyUnit Create(EnemyUnit enemyPrefab, Vector2 at);
    }
}
