using Lunacy.Runtime.Core.Systems.MenuManagement;
using Lunacy.Runtime.Core.Systems.MenuManagement.Factories;
using Lunacy.Runtime.UI.Base.Markers;
using UnityEngine;
using Zenject;

namespace Lunacy.Runtime.Installers
{
    public sealed class MenuInstaller : MonoInstaller
    {
        [SerializeField] private MenuViewer _menuViewer;

        private Canvas _canvas;

        public override void InstallBindings()
        {
            BindMenuViewer();
        }

        private void BindMenuViewer()
        {
            _canvas = FindObjectOfType<CanvasMarkerUI>().GetComponent<Canvas>();

            Container
                .Bind<MenuViewer>()
                .FromInstance(_menuViewer)
                .AsSingle();

            Container
                .Bind<IMenuFactory>()
                .To<DiMenuFactory>()
                .AsSingle()
                .WithArguments(_canvas);
        }
    }
}