using Lunacy.Core.Systems;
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
                .FromNewComponentOn(_volume.gameObject)
                .AsSingle()
                .NonLazy();
        }
    }
}