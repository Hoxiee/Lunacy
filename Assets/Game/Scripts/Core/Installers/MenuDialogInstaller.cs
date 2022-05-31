using Kato.DialogManagement;
using Kato.MenuManagement;
using UnityEngine;
using Zenject;

namespace Game.Scripts.Core.Installers
{
    public class MenuDialogInstaller : MonoInstaller
    {
        [SerializeField] private MenuViewer _menuViewer;
        [SerializeField] private DialogViewer _dialogViewer;

        public override void InstallBindings()
        {
            BindMenuViewer();
            BindDialogViewer();
        }

        private void BindMenuViewer()
        {
            Container
                .Bind<MenuViewer>()
                .FromInstance(_menuViewer)
                .AsSingle();

            Container
                .Bind<IMenuFactory>()
                .To<MenuFactory>()
                .AsSingle();
        }

        private void BindDialogViewer()
        {
            Container.Bind<DialogViewer>().FromInstance(_dialogViewer).AsSingle();
        }
    }
}