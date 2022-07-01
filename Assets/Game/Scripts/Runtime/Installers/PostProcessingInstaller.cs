using Game.Scripts.Runtime.Core.Systems.PostProcessor;
using UnityEngine;
using UnityEngine.Rendering;
using Zenject;

namespace Game.Scripts.Runtime.Installers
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