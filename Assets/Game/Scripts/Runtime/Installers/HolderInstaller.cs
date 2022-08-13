using Game.Scripts.Runtime.Gameplay.Units.Character;
using Game.Scripts.Runtime.Gameplay.Units.Enemy;
using Game.Scripts.Runtime.Gameplay.Weapons;
using UnityEngine;
using Zenject;

namespace Game.Scripts.Runtime.Installers
{
    public sealed class HolderInstaller : MonoInstaller
    {
        [SerializeField] private CharacterHolder _characters;
        [SerializeField] private EnemyHolder _enemies;
        [SerializeField] private WeaponHolder _weapons;
        
        public override void InstallBindings()
        {
            BindHolders();
        }
        
        private void BindHolders()
        {
            Container
                .Bind<CharacterHolder>()
                .FromScriptableObject(_characters)
                .AsSingle();

            Container
                .Bind<EnemyHolder>()
                .FromScriptableObject(_enemies)
                .AsSingle();

            Container
                .Bind<WeaponHolder>()
                .FromScriptableObject(_weapons)
                .AsSingle();
        }
    }
}