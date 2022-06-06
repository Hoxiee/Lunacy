using Kato.DialogManagement;
using UnityEngine;
using Zenject;

namespace Lunacy.Core.Installers
{
    public sealed class DialogInstaller : MonoInstaller
    {
        [SerializeField] private DialogViewer _dialogViewer;

        public override void InstallBindings()
        {
            Container.Bind<DialogViewer>().FromInstance(_dialogViewer).AsSingle();
        }
    }
}