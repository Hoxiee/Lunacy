using UnityEngine;

namespace Game.Scripts.Gameplay.Units.Player.Character.States
{
    public sealed class WalkingState : State
    {
        public WalkingState(CharacterBehaviour character, StateMachine stateMachine) : base(character, stateMachine)
        {
        }

        internal override void Enter()
        {
            base.Enter();

            Character.Animator.StartAnimation("walk");
        }

        internal override void Exit()
        {
            base.Exit();

            Character.Animator.StopAnimation();
        }

        internal override void FixedUpdate()
        {
            base.FixedUpdate();

            Move();
        }

        private void Move()
        {
            var velocity = Character.Input.actions["walk"].ReadValue<Vector2>();
            
            Character.Rigidbody.velocity = velocity * Character.BaseStats.Speed;
            
            if (velocity.magnitude > 0) return;
            
            StateMachine.ChangeState(Character.StandingState);
        }
    }
}