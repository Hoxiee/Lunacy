using Lunacy.Gameplay.Units;
using UnityEngine;
using Zenject;

namespace Game.Scripts.Runtime.Gameplay.Units.Enemy
{
    public sealed class EnemyUnit : Unit
    {
        // ReSharper disable once ClassNeverInstantiated.Global
        public sealed class Factory
        {
            private readonly DiContainer _diContainer;
            private readonly EnemyUnit _enemyUnitPrefab;

            public Factory(DiContainer diContainer, EnemyUnit enemyUnitPrefab)
            {
                _diContainer = diContainer;
                _enemyUnitPrefab = enemyUnitPrefab;
            }

            public EnemyUnit Create(Vector2 at)
            {
                return _diContainer.InstantiatePrefabForComponent<EnemyUnit>(
                    _enemyUnitPrefab, at, Quaternion.identity, null);
            }
        }
    }
}