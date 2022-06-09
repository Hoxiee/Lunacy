using UnityEngine;
using Zenject;

namespace Kato.MenuManagement
{
    public sealed class MenuInstaller : MonoInstaller
    {
        [SerializeField] private MenuViewer _menuViewer;
        [SerializeField] private Canvas _canvas;

        public override void InstallBindings()
        {
            BindMenuViewer();
        }

        private void BindMenuViewer()
        {
            Container
                .Bind<MenuViewer>()
                .FromInstance(_menuViewer)
                .AsSingle();

            Container
                .Bind<MenuViewer.Factory>()
                .AsSingle()
                .WithArguments(_canvas);
        }
    }
}