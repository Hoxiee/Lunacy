using UnityEngine;
using Zenject;

namespace Kato.DialogManagement
{
    public sealed class DialogInstaller : MonoInstaller
    {
        [SerializeField] private DialogViewer _dialogViewer;
        [SerializeField] private Canvas _canvas;

        public override void InstallBindings()
        {
            BindDialogViewer();
        }

        private void BindDialogViewer()
        {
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