using UnityEngine;

namespace Lunacy.Gameplay.Units.Player.Characters.States
{
    public sealed class WalkingState : State
    {
        public WalkingState(CharacterBehaviour character, StateMachine stateMachine) : base(character, stateMachine)
        {
        }

        internal override void Enter()
        {
            base.Enter();

            Character.Animator.StartAnimation(CharacterConst.WalkAction);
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
            var velocity = Character.Input.actions[CharacterConst.WalkAction].ReadValue<Vector2>();
            
            Character.Rigidbody.velocity = velocity * (Character.BaseStats.Speed * 10f);
            
            if (velocity.magnitude > 0) return;
            
            StateMachine.ChangeState(Character.StandingState);
        }
    }
}