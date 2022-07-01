using Game.Scripts.Runtime.Core.Infrastructure.Game;
using Game.Scripts.Runtime.Core.Infrastructure.Game.Services;
using UnityEngine;
using Zenject;

namespace Game.Scripts.Runtime.Installers
{
    public sealed class BootstrapInstaller : MonoInstaller
    {
        [SerializeField] private MonoBehaviourService[] _services;
        [SerializeField] private GameObject[] _staticServices;

        private Transform _serviceContainer;

        public override void InstallBindings()
        {
            BindSceneLoader();
            BindGameRunner();
            BindGameServices();
            BindStaticGameServices();
        }

        private void BindSceneLoader()
        {
            Container
                .Bind<SceneLoader>()
                .AsSingle()
                .NonLazy();
        }

        private void BindGameRunner()
        {
            Container
                .BindInterfacesAndSelfTo<GameRunner>()
                .AsSingle()
                .NonLazy();
        }

        private void BindGameServices()
        {
            CreateServiceContainerIfNeeded();
            
            foreach (var service in _services)
            {
                Container
                    .Bind(service.GetType())
                    .FromComponentInNewPrefab(service.gameObject)
                    .WithGameObjectName($"[Service] {service.name}")
                    .UnderTransform(_serviceContainer)
                    .AsSingle()
                    .NonLazy();
            }
        }

        private void BindStaticGameServices()
        {
            CreateServiceContainerIfNeeded();

            foreach (var service in _staticServices)
            {
                var serviceObj = Instantiate(service, _serviceContainer);

                serviceObj.name = $"[Static Service] {service.name}";
                
                Container.QueueForInject(serviceObj);
            }
        }

        private void CreateServiceContainerIfNeeded()
        {
            if (_serviceContainer == true) return;

            _serviceContainer = new GameObject("[SERVICES]").transform;

            DontDestroyOnLoad(_serviceContainer);
        }
    }
}