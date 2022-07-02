using FishNet.Managing;
using FishNet.Managing.Scened;
using FishNet.Transporting;
using FishNet.Transporting.Multipass;
using UnityEngine;

namespace Game.Scripts.Runtime.Core.Infrastructure.Game.StateMachine.States
{
    public sealed class LobbyState : GameState
    {
        private readonly SceneLoader _sceneLoader;
        private readonly NetworkManager _networkManager;

        public LobbyState(GameRunner gameRunner, GameStateMachine stateMachine, SceneLoader sceneLoader,
            NetworkManager networkManager) : base(gameRunner, stateMachine)
        {
            _sceneLoader = sceneLoader;
            _networkManager = networkManager;
        }

        internal override void Enter()
        {
            Debug.Log("[GAME STATES] Entered to LobbyState");

            if (_networkManager)
            {
                #if UNITY_DEBUG
                if (!_networkManager.ServerManager.Started)
                {
                    _networkManager.ServerManager.StartConnection();
                }
                #endif

                var multipass = _networkManager.TransportManager.GetTransport<Multipass>() as Multipass;
                if (multipass != null)
                {
                    multipass.SetClientTransport(0);
                }

                _networkManager.ClientManager.StartConnection();

                _networkManager.ClientManager.OnClientConnectionState += state =>
                {
                    if (state.ConnectionState == LocalConnectionState.Started)
                    {
                        _networkManager.SceneManager.LoadGlobalScenes(new SceneLoadData("LobbyScene")
                        {
                            ReplaceScenes = ReplaceOption.All
                        });
                    }
                };
            }
            else
            {
                _sceneLoader.LoadSceneAsync("LobbyScene");
            }
        }

        internal override void Exit()
        {
            
        }
    }
}