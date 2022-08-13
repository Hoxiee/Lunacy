using UnityEngine;

namespace Game.Scripts.Runtime.Gameplay.Weapons
{
    public abstract class Weapon : MonoBehaviour
    {
        [field: SerializeField]
        public string Id { get; protected set; }
        
        [field: SerializeField]
        public string Name { get; protected set; }
        
        public abstract void PerformAttack(ushort damage);
        public abstract void PerformCriticalAttack(ushort damage, float criticalModifier);
    }
}