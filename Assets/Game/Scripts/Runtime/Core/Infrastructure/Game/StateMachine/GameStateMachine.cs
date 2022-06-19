namespace Lunacy.Core.Infrastructure.Game.StateMachine
{
    public sealed class GameStateMachine
    {
        internal GameState CurrentState { get; private set; }
        internal GameState PreviousState { get; private set; }

        public GameStateMachine(GameState initState)
        {
            CurrentState = initState;
            CurrentState.Enter();
        }

        internal void ChangeState(GameState newState)
        {
            CurrentState?.Exit();
            PreviousState = CurrentState;
            CurrentState = newState;
            CurrentState.Enter();
        }

        internal void ExitState()
        {
            CurrentState?.Exit();
        }
    }
}