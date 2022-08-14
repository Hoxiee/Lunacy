using System.Linq;
using UnityEngine;

namespace Lunacy.Runtime.Gameplay.Entities.Units.Enemy
{
    [CreateAssetMenu(fileName = "Enemy Holder", menuName = "Lunacy/Enemy Holder", order = 51)]
    public sealed class EnemyHolder : ScriptableObject
    {
        [field: SerializeField] 
        public EnemyUnit[] AllEnemies { get; private set; } = new EnemyUnit[0];

        public EnemyUnit GetEnemyById(string id)
        {
            return AllEnemies.First(ch => ch.Id == id);
        }

        public bool Contains(string id)
        {
            return AllEnemies.First(x => x.Id == id) != null;
        }
    }
}