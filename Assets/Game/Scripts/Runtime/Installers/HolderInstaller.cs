using Lunacy.Runtime.Gameplay.Entities.Units.Character;
using Lunacy.Runtime.Gameplay.Entities.Units.Enemy;
using Lunacy.Runtime.Gameplay.Weapons;
using UnityEngine;
using Zenject;

namespace Lunacy.Runtime.Installers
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