using System;
using FishNet.Transporting.Tugboat;
using Game.Scripts.Runtime.Core.Network;
using UnityEngine;

namespace Game.Scripts.Runtime.Core.Infrastructure.Game.StateMachine.States
{
    public sealed class LobbyState : GameState
    {
        private ConnectionProvider.ConnectionType _connectionType;

        private readonly ConnectionProvider _connectionProvider;

        public LobbyState(GameRunner gameRunner, GameStateMachine stateMachine, ConnectionProvider connectionProvider) 
            : base(gameRunner, stateMachine)
        {
            _connectionProvider = connectionProvider;
        }

        internal override void Enter()
        {
            Debug.Log("[GAME STATES] Entered to LobbyState. Waiting network type selection...");

            switch (_connectionType)
            {
                case ConnectionProvider.ConnectionType.None:
                    Debug.Log("[GAME STATES][LOBBY STATE] Connection type not selected");
                    StateMachine.ChangeState(GameRunner.MainMenuState);
                    break;
                case ConnectionProvider.ConnectionType.Client:
                    _connectionProvider.StartClient();
                    break;
                case ConnectionProvider.ConnectionType.Server:
                    _connectionProvider.StartServer();
                    break;
                case ConnectionProvider.ConnectionType.Host:
                    _connectionProvider.StartHost<Tugboat>();
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        internal override void Exit()
        {
            _connectionType = ConnectionProvider.ConnectionType.None;
        }

        public void ChangeNetworkType(ConnectionProvider.ConnectionType connection)
        {
            _connectionType = connection;
        }
    }
}