using Kato.Localization;
using Lunacy.Core;
using Lunacy.Core.Infrastructure.Game;
using Lunacy.Core.Integrations.Discord;
using Mirror;
using UnityEngine;
using Zenject;

namespace Game.Scripts.Runtime.Installers
{
    public sealed class BootstrapInstaller : MonoInstaller
    {
        #if UNITY_DEBUG
        [SerializeField] private Debug.Scripts.DebugBehaviour _debug;
        [Space]
        #endif
        #if UNITY_STANDALONE
        [SerializeField] private DiscordBehaviour _discord;
        #endif
        [SerializeField] private GameLocalization _localization;
        [SerializeField] private GameSettings _gameSettings;
        [SerializeField] private NetworkManager _networkManager;

        private Transform _container;

        public override void InstallBindings()
        {
            CreateServicesContainer();
            
            BindGameBootstrapper();
            BindSceneLoader();
            BindGameRunner();
            BindGameServices();
            
            #if UNITY_DEBUG
            BindDebug();
            #endif
        }

        private void CreateServicesContainer()
        {
            _container = new GameObject("[SERVICES]").transform;
            
            DontDestroyOnLoad(_container);
            
            _container.SetAsFirstSibling();
        }

        private void BindGameBootstrapper()
        {
            Container
                .Bind<ICoroutineRunner>()
                .To<GameBootstrapper>()
                .FromNewComponentOnNewGameObject()
                .WithGameObjectName("[Service] Game Bootstrapper")
                .UnderTransform(_container)
                .AsSingle()
                .NonLazy();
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
                .Bind<GameRunner>()
                .AsSingle()
                .NonLazy();
        }
        
        private void BindGameServices()
        {
            #if UNITY_STANDALONE
            Container
                .Bind<DiscordBehaviour>()
                .FromComponentInNewPrefab(_discord.gameObject)
                .WithGameObjectName("[Service] Discord")
                .UnderTransform(_container)
                .AsSingle()
                .NonLazy();
            #endif

            Container
                .Bind<GameLocalization>()
                .FromComponentInNewPrefab(_localization.gameObject)
                .WithGameObjectName("[Service] Localization")
                .UnderTransform(_container)
                .AsSingle()
                .NonLazy();

            Container
                .Bind<GameSettings>()
                .FromComponentInNewPrefab(_gameSettings.gameObject)
                .WithGameObjectName("[Service] Game Settings")
                .UnderTransform(_container)
                .AsSingle()
                .NonLazy();

            Container
                .Bind<NetworkManager>()
                .FromComponentInNewPrefab(_networkManager.gameObject)
                .WithGameObjectName("[Service] Network Manager")
                .UnderTransform(_container)
                .AsSingle()
                .NonLazy();
        }

#if UNITY_DEBUG
        private void BindDebug()
        {
            Container
                .Bind<Debug.Scripts.DebugBehaviour>()
                .FromComponentInNewPrefab(_debug.gameObject)
                .WithGameObjectName("[Service] DEBUG")
                .UnderTransform(_container)
                .AsSingle()
                .NonLazy();
        }
#endif
    }
}