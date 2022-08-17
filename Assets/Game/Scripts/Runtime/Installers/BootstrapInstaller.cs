using System;
using System.Linq;
using FishNet;
using Lunacy.Runtime.Core.Infrastructure.Game;
using Lunacy.Runtime.Core.Infrastructure.Game.Services;
using Lunacy.Runtime.Core.Network;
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
            
            SpawnGameObjects();
            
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
            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                var types = assembly.GetTypes()
                    .Where(t => t.IsClass && !t.IsAbstract && t.IsSubclassOf(typeof(IService)) && 
                                t.BaseType != typeof(MonoBehaviourService));
                
                foreach (var type in types)
                {
                    Container
                        .Bind(type)
                        .FromNew()
                        .AsSingle()
                        .NonLazy();
                }
            }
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

        private void SpawnGameObjects()
        {
            if (_spawnedObjectsContainer == true) return;

            _serviceContainer = new GameObject("[Spawned]").transform;

            DontDestroyOnLoad(_serviceContainer);

            foreach (var service in _objectsToSpawn)
            {
                Container.QueueForInject(Instantiate(service, _serviceContainer));
            }
        }

        private void BindServerService()
        {
            Container
                .Bind<ConnectionProvider>()
                .AsSingle()
                .WithArguments(InstanceFinder.NetworkManager);
        }
    }
}