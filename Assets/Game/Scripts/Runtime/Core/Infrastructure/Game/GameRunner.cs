using Game.Scripts.Runtime.Core.Infrastructure.Game.StateMachine;
using Game.Scripts.Runtime.Core.Infrastructure.Game.StateMachine.States;
using Game.Scripts.Runtime.Core.Network;
using Zenject;

namespace Game.Scripts.Runtime.Core.Infrastructure.Game
{
    public sealed class GameRunner : IInitializable
    {
        public BootstrapState BootstrapState { get; private set; }
        public MainMenuState MainMenuState { get; private set; }
        public LobbyState LobbyState { get; private set; }
        public GameplayState GameplayState { get; private set; }

        private readonly GameStateMachine _stateMachine = new();

        public GameState CurrentState => _stateMachine.CurrentState;

        public GameRunner(SceneLoader sceneLoader, ConnectionProvider connectionProvider)
        {
            BootstrapState = new BootstrapState(this, _stateMachine);
            MainMenuState = new MainMenuState(this, _stateMachine, sceneLoader);
            LobbyState = new LobbyState(this, _stateMachine, connectionProvider);
            GameplayState = new GameplayState(this, _stateMachine, sceneLoader);
        }

        public void Initialize()
        {
            _stateMachine.Initialize(BootstrapState);
        }

        public void RequestState(GameState newState)
        {
            if (_stateMachine.CurrentState.GetType() == newState.GetType()) return;
            
            _stateMachine.ChangeState(newState);
        }
    }
}