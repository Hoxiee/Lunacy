using UnityEngine;

namespace Lunacy.Gameplay.Units.Player.Characters.StateMachine.States
{
    public sealed class WalkingState : CharacterState
    {
        private const float SpeedModifier = 10f;
        
        public WalkingState(CharacterBehaviour character, CharacterStateMachine stateMachine) : base(character, stateMachine)
        {
        }

        internal override void Enter()
        {
            Character.Animator.StartAnimation(CharacterConst.Animations.Walk);
        }

        internal override void Exit()
        {
            Character.Animator.StopAnimation();
        }

        internal override void FixedUpdate()
        {
            Move();
        }

        private void Move()
        {
            var velocity = Character.Input.actions[CharacterConst.InputActions.Walk].ReadValue<Vector2>();
            
            Character.Rigidbody.velocity = velocity * (Character.BaseStats.Speed * SpeedModifier);
            
            if (velocity.magnitude > 0) return;
            
            StateMachine.ChangeState(Character.StandingState);
        }
    }
}