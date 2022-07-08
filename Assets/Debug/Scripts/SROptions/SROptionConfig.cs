using Debug.Scripts.SROptions.Base;
using FishNet;
using FishNet.Transporting;
using Game.Scripts.Runtime.Core.Infrastructure.Game;
using Game.Scripts.Runtime.Core.Network;
using Plugins.RuntimeInspector.Scripts;
using SRDebugger;
using UnityEditor;
using UnityEngine;

namespace Debug.Scripts.SROptions
{
    // ReSharper disable once InconsistentNaming
    public sealed class SROptionConfig : SROption
    {
        private bool _hierarchyAndInspectorVisibility;
        
        private readonly GameRunner _gameRunner;
        private readonly ConnectionProvider _connectionProvider;

        public SROptionConfig(GameRunner gameRunner, ConnectionProvider connectionProvider, HierarchyAndInspectorViewer hierarchyAndInspectorViewer)
        {
            _gameRunner = gameRunner;
            _connectionProvider = connectionProvider;
            
            InstallQuit();
            InstallHierarchyAndInspectorViewer(hierarchyAndInspectorViewer);
            InstallNetwork();
        }

        private void InstallQuit()
        {
            #if UNITY_EDITOR
            AddMethodOption(name: "Quit Game", callback: EditorApplication.ExitPlaymode, category: "Debug Config", sortPriority: -10);
            #else
            AddMethodOption(name: "Quit Game", callback: Application.Quit, category: "Debug Config", sortPriority: -10);
            #endif
        }

        private void InstallHierarchyAndInspectorViewer(HierarchyAndInspectorViewer viewer)
        {
            if (viewer == null) return;
            
            AddVarOption("Hierarchy and Inspector",
                getter: () => _hierarchyAndInspectorVisibility,
                setter: value =>
                {
                    _hierarchyAndInspectorVisibility = value;
                    if (value) viewer.Open();
                    else viewer.Close();
                },
                category: "Debug Config",
                sortPriority: -10);
        }

        private void InstallNetwork()
        {
            var stopConnectionOption = OptionDefinition.FromMethod("Stop Connection",
                callback: () =>
                {
                    _gameRunner.RequestState(_gameRunner.MainMenuState);

                    if (InstanceFinder.NetworkManager.IsServerOnly)        _connectionProvider.StopServer();
                    else if (InstanceFinder.NetworkManager.IsClientOnly)   _connectionProvider.StopClient();
                    else if (InstanceFinder.NetworkManager.IsHost)         _connectionProvider.StopHost();
                },
                category: "Debug Network",
                sortPriority: -4);
            
            AddMethodOption("Host",
                callback: () =>
                {
                    if (_gameRunner.CurrentState != _gameRunner.MainMenuState) return;
                    
                    InstanceFinder.ClientManager.OnClientConnectionState -= RemoveOptionClient;
                    
                    _gameRunner.LobbyState.ChangeNetworkType(ConnectionProvider.ConnectionType.Host);
                    _gameRunner.RequestState(_gameRunner.LobbyState);
                    
                    SRDebug.Instance.AddOption(stopConnectionOption);
                }, 
                category: "Debug Network",
                sortPriority: -5);
            
            AddMethodOption("Server",
                callback: () =>
                {
                    if (_gameRunner.CurrentState != _gameRunner.MainMenuState) return;

                    InstanceFinder.ServerManager.OnServerConnectionState += RemoveOptionServer;
                    
                    _gameRunner.LobbyState.ChangeNetworkType(ConnectionProvider.ConnectionType.Server);
                    _gameRunner.RequestState(_gameRunner.LobbyState);
                    
                    SRDebug.Instance.AddOption(stopConnectionOption);
                }, 
                category: "Debug Network",
                sortPriority: -5);
            
            AddMethodOption("Client",
                callback: () =>
                {
                    if (_gameRunner.CurrentState != _gameRunner.MainMenuState) return;

                    InstanceFinder.ClientManager.OnClientConnectionState += RemoveOptionClient;
                    
                    _gameRunner.LobbyState.ChangeNetworkType(ConnectionProvider.ConnectionType.Client);
                    _gameRunner.RequestState(_gameRunner.LobbyState);
                    
                    SRDebug.Instance.AddOption(stopConnectionOption);
                }, 
                category: "Debug Network",
                sortPriority: -5);
            
            void RemoveOptionServer(ServerConnectionStateArgs state)
            {
                if (state.ConnectionState == LocalConnectionState.Stopped)
                {
                    _gameRunner.RequestState(_gameRunner.MainMenuState);
                    SRDebug.Instance.RemoveOption(stopConnectionOption);
                }
            }
            
            void RemoveOptionClient(ClientConnectionStateArgs state)
            {
                if (state.ConnectionState == LocalConnectionState.Stopped)
                {
                    _gameRunner.RequestState(_gameRunner.MainMenuState);
                    SRDebug.Instance.RemoveOption(stopConnectionOption);
                }
            }
        }
    }
}