using Game.Scripts.Runtime.Gameplay.Units.Character.Data;

namespace Game.Scripts.Runtime.Gameplay.Units.Character.StateMachine.States
{
    public sealed class DeathState : CharacterState
    {
        public DeathState(CharacterUnit character, CharacterStateMachine stateMachine) : base(character, stateMachine)
        {
        }

        internal override void Enter()
        {
            Character.Animator.StartAnimation(CharacterConst.Animations.Death);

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
    }
}