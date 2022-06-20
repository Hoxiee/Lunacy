using System;
using Lunacy.Core.Infrastructure.Game.StateMachine;
using Lunacy.Core.Infrastructure.Game.StateMachine.States;
using UnityEngine.SceneManagement;
using Zenject;

namespace Lunacy.Core.Infrastructure.Game
{
    public sealed class GameRunner : IInitializable
    {
        public BootstrapState BootstrapState { get; private set; }
        public MainMenuState MainMenuState { get; private set; }
        public LobbyState LobbyState { get; private set; }
        public GameplayState GameplayState { get; private set; }

        private readonly GameStateMachine _stateMachine = new();

        public GameRunner(SceneLoader sceneLoader)
        {
            BootstrapState = new BootstrapState(this, _stateMachine);
            MainMenuState = new MainMenuState(this, _stateMachine, sceneLoader);
            LobbyState = new LobbyState(this, _stateMachine, sceneLoader);
            GameplayState = new GameplayState(this, _stateMachine, sceneLoader);
        }

        #if !UNITY_EDITOR
        public void Initialize()
        {
            _stateMachine.Init(BootstrapState);
        }
        #endif

        #if UNITY_EDITOR
        public void Initialize()
        {
            _stateMachine.Init(SceneManager.GetActiveScene().name switch {
                "BootScene" => BootstrapState,
                "MainMenuScene" => MainMenuState,
                "LobbyScene" => LobbyState,
                "GameplayState" => GameplayState,
                _ => throw new ArgumentOutOfRangeException()
            });
        }
        #endif
        
        public void RequestState(GameState newState)
        {
            if (_stateMachine.CurrentState.GetType() == newState.GetType()) return;
            
            _stateMachine.ChangeState(newState);
        }
    }
}