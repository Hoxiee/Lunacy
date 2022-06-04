namespace Game.Scripts.Gameplay.Units.Player.Character
{
    public sealed class StateMachine
    {
        internal State CurrentState { get; private set; }
        internal State PreviousState { get; private set; }

        internal void Init(State initState)
        {
            CurrentState = initState;
            CurrentState.Enter();
        }

        internal void ChangeState(State newState)
        {
            CurrentState?.Exit();
            PreviousState = CurrentState;
            CurrentState = newState;
            CurrentState.Enter();
        }

        internal void Destroy()
        {
            CurrentState?.Exit();
        }
    }
}