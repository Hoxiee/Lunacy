using FishNet;
using Lunacy.Runtime.Core.Infrastructure.Game;
using Lunacy.Runtime.Core.Infrastructure.Game.Services;
using Lunacy.Runtime.Core.Network;
using Lunacy.Runtime.Core.Utility.Prefs;
using UnityEngine;
using Zenject;

namespace Lunacy.Runtime.Installers
{
    public sealed class BootstrapInstaller : MonoInstaller
    {
        [SerializeField] private MonoBehaviourService[] _monoServices;
        [SerializeField] private GameObject[] _objectsToSpawn;

        private Transform _serviceContainer;
        private Transform _spawnedObjectsContainer;

        public override void InstallBindings()
        {
            BindSceneLoader();
            BindGameRunner();
            
            BindServices();
            BindMonoServices();
            
            SpawnGameObjectServices();
            
            BindServerService();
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

        private void BindServices()
        {
            
        }

        private void BindMonoServices()
        {
            if (_serviceContainer == true) return;

            _serviceContainer = new GameObject("[SERVICES]").transform;

            DontDestroyOnLoad(_serviceContainer);
            
            foreach (var service in _monoServices)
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

        private void BindServerService()
        {
            Container
                .Bind<ConnectionProvider>()
                .AsSingle()
                .WithArguments(InstanceFinder.NetworkManager);
        }

        private void SpawnGameObjectServices()
        {
            if (_spawnedObjectsContainer == true) return;

            _serviceContainer = new GameObject("[SPAWNED]").transform;

            DontDestroyOnLoad(_serviceContainer);

            foreach (var service in _objectsToSpawn)
            {
                Container.QueueForInject(Instantiate(service, _serviceContainer));
            }
        }
    }
}