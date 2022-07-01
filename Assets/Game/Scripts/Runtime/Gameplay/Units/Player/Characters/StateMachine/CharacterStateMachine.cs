namespace Game.Scripts.Runtime.Gameplay.Units.Player.Characters.StateMachine
{
    public sealed class CharacterStateMachine
    {
        internal CharacterState CurrentState { get; private set; }
        internal CharacterState PreviousState { get; private set; }

        internal void Init(CharacterState initState)
        {
            CurrentState = initState;
            CurrentState.Enter();
        }

        internal void ChangeState(CharacterState newState)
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