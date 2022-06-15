using Lunacy.Gameplay.Units.Player.Characters.Modules;
using UnityEngine;

namespace Lunacy.Gameplay.Units.Player.Characters.StateMachine.States
{
    public sealed class DashingState : CharacterState
    {
        private float _currentDashingTime = DefaultDashingTime;
        private Vector2 _direction;

        private readonly CharacterTrailModule _characterTrail;

        private const float DefaultDashingTime = .2f;

        public DashingState(CharacterBehaviour character, CharacterStateMachine stateMachine) : base(character, stateMachine)
        {
            _characterTrail = Character.ModuleResolver.Resolve<CharacterTrailModule>();
        }

        internal override void Enter()
        {
            Character.Animator.StartAnimation(CharacterConst.Animations.Dash);

            _direction = Character.Rigidbody.velocity.normalized.magnitude > 0
                ? Character.Rigidbody.velocity.normalized
                : new Vector2((int)Character.Direction, 0);
            _direction *= Character.BaseStats.DashLength;
            
            if (Character.BaseStats.EmittingTrailIf is CharacterBaseStats.TrailCondition.Always or
                CharacterBaseStats.TrailCondition.OnDash)
            {
                _characterTrail.EnableTrail();
            }
        }

        internal override void Exit()
        {
            Character.Animator.StopAnimation();
            
            if (Character.BaseStats.EmittingTrailIf is CharacterBaseStats.TrailCondition.Always or 
                CharacterBaseStats.TrailCondition.OnDash)
            {
                _characterTrail.DisableTrail();
            }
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