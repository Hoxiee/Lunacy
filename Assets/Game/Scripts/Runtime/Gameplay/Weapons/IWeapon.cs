namespace Game.Scripts.Runtime.Gameplay.Weapons
{
    public interface IWeapon
    {
        public void PerformAttack(ushort damage);
        public void PerformCriticalAttack(ushort damage, float modifier);
    }
}