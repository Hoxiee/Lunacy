using Lunacy.Gameplay.Units.Player.Characters.Modules;
using UnityEngine;

namespace Lunacy.Gameplay.Units.Player.Characters.StateMachine.States
{
    public sealed class DashingState : CharacterState
    {
        private float _currentDashingTime;
        private Vector2 _direction;

        private CharacterTrailModule _characterTrail;

        private const float DefaultDashingTime = .2f;

        public DashingState(CharacterBehaviour character, CharacterStateMachine stateMachine) : base(character, stateMachine)
        {
            Character.ModuleResolver.Resolve<CharacterTrailModule>();
        }

        internal override void Enter()
        {
            Character.Animator.StartAnimation(CharacterConst.Animations.Dash);

            _characterTrail.EnableTrail();
        }

        internal override void Exit()
        {
            Character.Animator.StopAnimation();
            
            _characterTrail.DisableTrail();
        }

        internal override void FixedUpdate()
        {
            Character.Rigidbody.MovePosition(Character.Rigidbody.position + _direction * _currentDashingTime);

            if ((_currentDashingTime -= Time.fixedDeltaTime) > 0) return;

            _currentDashingTime = DefaultDashingTime;
            Character.Rigidbody.velocity = Vector2.zero;

            StateMachine.ChangeState(
                Character.Input.actions[CharacterConst.InputActions.Walk].ReadValue<Vector2>().magnitude > 0
                    ? Character.WalkingState
                    : Character.StandingState);
        }
    }
}