namespace Lunacy.Core.Infrastructure.Game.StateMachine
{
    public sealed class GameStateMachine
    {
        internal GameState CurrentState { get; private set; }

        public GameStateMachine()
        {
        }
        
        public GameStateMachine(GameState initState)
        {
            Init(initState);
        }

        internal void Init(GameState initState)
        {
            CurrentState = initState;
            CurrentState.Enter();
        }
        
        internal void ChangeState(GameState newState)
        {
            CurrentState?.Exit();
            CurrentState = newState;
            CurrentState.Enter();
        }

        internal void ExitState()
        {
            CurrentState?.Exit();
        }
    }
}