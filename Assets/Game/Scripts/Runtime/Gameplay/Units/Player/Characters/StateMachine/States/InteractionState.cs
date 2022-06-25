namespace Lunacy.Gameplay.Units.Player.Characters.StateMachine.States
{
    public sealed class InteractionState : CharacterState
    {
        public InteractionState(CharacterBehaviour character, CharacterStateMachine stateMachine) : base(character, stateMachine)
        {
        }

        internal override void Enter()
        {
            Character.Animator.StartAnimation(CharacterConst.Animations.Interact, false);
        }

        internal override void Exit()
        {
            Character.Animator.StopAnimation();
        }

        public void Cancel()
        {
            StateMachine.ChangeState(Character.StandingState);
        }
    }
}