using Lunacy.Runtime.Core.Systems.PostProcessor;
using UnityEngine;
using UnityEngine.Rendering;
using Zenject;

namespace Lunacy.Runtime.Installers
{
    public sealed class PostProcessingInstaller : MonoInstaller
    {
        [SerializeField] private Volume _volume;

        public override void InstallBindings()
        {
            BindPostProcessingWorker();
        }

        private void BindPostProcessingWorker()
        {
            Container
                .Bind<PostProcessingWorker>()
                .FromNew()
                .AsSingle()
                .WithArguments(_volume)
                .NonLazy();
        }
    }
}