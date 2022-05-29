using Kato.MenuManagement;
using UnityEngine;
using Zenject;

namespace Game.Scripts.Core.Installers
{
    public class MenuSwitcherInstaller : MonoInstaller
    {
        [SerializeField] private MenuSwitcher menuSwitcher;

        public override void InstallBindings()
        {
            Container
                .Bind<MenuSwitcher>()
                .FromInstance(menuSwitcher)
                .AsSingle()
                .NonLazy();

            Container
                .Bind<IMenuFactory>()
                .To<MenuFactory>()
                .AsSingle();
        }
    }
}