using Lunacy.Runtime.Core.Systems.DialogManagement;
using UnityEngine;
using Zenject;

namespace Lunacy.Runtime.Installers
{
    public sealed class DialogInstaller : MonoInstaller
    {
        [SerializeField] private DialogViewer _dialogViewer;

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
        }
    }
}