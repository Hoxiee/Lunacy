using Game.Scripts.Runtime.Gameplay.Units.Character.Data;

namespace Game.Scripts.Runtime.Gameplay.Units.Character.StateMachine.States
{
    public sealed class InteractionState : CharacterState
    {
        public InteractionState(CharacterUnit character, CharacterStateMachine stateMachine) : base(character, stateMachine)
        {
        }

        internal override void Enter()
        {
            Character.Animator.StartAnimation(CharacterConst.Animations.Interact, false);

            if (Character.IsOwner)
            {
                
            }
        }

        internal override void Exit()
        {
            Character.Animator.StopAnimation();
            
            if (Character.IsOwner)
            {
                
            }
        }

        public void Cancel()
        {
            Character.ChangeState<StandingState>();
        }
    }
}