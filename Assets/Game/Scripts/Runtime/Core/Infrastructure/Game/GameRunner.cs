using Lunacy.Core.Infrastructure.Game.StateMachine;
using Lunacy.Core.Infrastructure.Game.StateMachine.States;

namespace Lunacy.Core.Infrastructure.Game
{
    public sealed class GameRunner
    {
        public BootstrapState BootstrapState { get; private set; }
        public MainMenuState MainMenuState { get; private set; }
        public LobbyState LobbyState { get; private set; }
        public GameplayState GameplayState { get; private set; }

        private readonly GameStateMachine _stateMachine;

        public GameRunner()
        {
            BootstrapState = new BootstrapState(this, _stateMachine);
            MainMenuState = new MainMenuState(this, _stateMachine);
            LobbyState = new LobbyState(this, _stateMachine);
            GameplayState = new GameplayState(this, _stateMachine);
            
            _stateMachine = new GameStateMachine(BootstrapState);
        }

        public void RequestState(GameState newState)
        {
            if (_stateMachine.CurrentState.GetType() == newState.GetType()) return;
            
            _stateMachine.ChangeState(newState);
        }
    }
}