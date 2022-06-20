using Kato.Localization;
using Lunacy.Core;
using Lunacy.Core.Infrastructure.Game;
using Lunacy.Core.Integrations.Discord;
using Mirror;
using Sirenix.OdinInspector;
using UnityEngine;
using Zenject;

namespace Game.Scripts.Runtime.Installers
{
    public sealed class BootstrapInstaller : MonoInstaller
    {
        #region Services
        
        #if UNITY_DEBUG
        [FoldoutGroup("Services")] [SerializeField] private Debug.Scripts.DebugBehaviour _debug;
        #endif
        [FoldoutGroup("Services")] [SerializeField] private GameSettings _gameSettings;
        [FoldoutGroup("Services")] [SerializeField] private GameLocalization _localization;
        #if UNITY_STANDALONE
        [FoldoutGroup("Services")] [SerializeField] private DiscordBehaviour _discord;
        #endif
        [FoldoutGroup("Services")] [SerializeField] private NetworkManager _networkManager;
        
        #endregion

        public override void InstallBindings()
        {
            BindSceneLoader();
            BindGameRunner();
            BindGameServices();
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
            #if UNITY_DEBUG
            Container
                .Bind<Debug.Scripts.DebugBehaviour>()
                .FromComponentInNewPrefab(_debug.gameObject)
                .WithGameObjectName("[Service] DEBUG")
                .UnderTransformGroup("[SERVICES]")
                .AsSingle()
                .NonLazy();
            #endif

            Container
                .Bind<GameSettings>()
                .FromComponentInNewPrefab(_gameSettings.gameObject)
                .WithGameObjectName("[Service] Game Settings")
                .UnderTransformGroup("[SERVICES]")
                .AsSingle()
                .NonLazy();
            
            Container
                .Bind<GameLocalization>()
                .FromComponentInNewPrefab(_localization.gameObject)
                .WithGameObjectName("[Service] Localization")
                .UnderTransformGroup("[SERVICES]")
                .AsSingle()
                .NonLazy();
            
            Container
                .Bind<NetworkManager>()
                .FromComponentInNewPrefab(_networkManager.gameObject)
                .WithGameObjectName("[Service] Network Manager")
                .UnderTransformGroup("[SERVICES]")
                .AsSingle()
                .NonLazy();
            
            #if UNITY_STANDALONE
            Container
                .Bind<DiscordBehaviour>()
                .FromComponentInNewPrefab(_discord.gameObject)
                .WithGameObjectName("[Service] Discord")
                .UnderTransformGroup("[SERVICES]")
                .AsSingle()
                .NonLazy();
            #endif
        }
    }
}