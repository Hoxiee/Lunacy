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
            Container.BindInstance(menuSwitcher).AsSingle().NonLazy();
        }
    }
}