using Game.Scripts.Runtime.UI.Base.Markers;
using Kato.DialogManagement;
using UnityEngine;
using Zenject;

namespace Game.Scripts.Runtime.Installers
{
    public sealed class DialogInstaller : MonoInstaller
    {
        [SerializeField] private DialogViewer _dialogViewer;
        
        private Canvas _canvas;

        public override void InstallBindings()
        {
            BindDialogViewer();
        }

        private void BindDialogViewer()
        {
            _canvas = FindObjectOfType<CanvasMarkerDialog>().GetComponent<Canvas>();

            Container
                .Bind<DialogViewer>()
                .FromInstance(_dialogViewer)
                .AsSingle();

            Container
                .Bind<DialogViewer.Factory>()
                .AsSingle()
                .WithArguments(_canvas);
        }
    }
}