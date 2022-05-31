using Kato.MenuManagement;
using UnityEngine;
using Zenject;

namespace Game.Scripts.Core.Installers
{
    public class MenuInstaller : MonoInstaller
    {
        [SerializeField] private MenuViewer _menuViewer;

        public override void InstallBindings()
        {
            Container.Bind<MenuViewer>().FromInstance(_menuViewer).AsSingle();

            Container.Bind<IMenuFactory>().To<MenuFactory>().AsSingle();
        }
    }
}