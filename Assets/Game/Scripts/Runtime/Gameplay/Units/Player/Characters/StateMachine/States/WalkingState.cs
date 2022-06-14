using Lunacy.Gameplay.Units.Player.Characters.Modules;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Lunacy.Gameplay.Units.Player.Characters.StateMachine.States
{
    public sealed class WalkingState : CharacterState
    {
        private const float SpeedModifier = 10f;

        private readonly CharacterTrailModule _characterTrail;
        
        public WalkingState(CharacterBehaviour character, CharacterStateMachine stateMachine) : base(character, stateMachine)
        {
            _characterTrail = Character.ModuleResolver.Resolve<CharacterTrailModule>();
        }

        internal override void Enter()
        {
            Character.Animator.StartAnimation(CharacterConst.Animations.Walk);
            
            if (Character.BaseStats.TrailEmittingIf is CharacterBaseStats.TrailCondition.Always or
                CharacterBaseStats.TrailCondition.OnWalk)
            {
                _characterTrail.EnableTrail();
            }

            Character.Input.actions[CharacterConst.InputActions.Dash].started += OnDash;
        }

        internal override void Exit()
        {
            Character.Animator.StopAnimation();

            if (Character.BaseStats.TrailEmittingIf is CharacterBaseStats.TrailCondition.Always or
                CharacterBaseStats.TrailCondition.OnWalk)
            {
                _characterTrail.DisableTrail();
            }

            Character.Input.actions[CharacterConst.InputActions.Dash].started -= OnDash;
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

        private void OnDash(InputAction.CallbackContext context)
        {
            if (Character.CanDash)
            {
                StateMachine.ChangeState(Character.DashingState);
            }
        }
    }
}