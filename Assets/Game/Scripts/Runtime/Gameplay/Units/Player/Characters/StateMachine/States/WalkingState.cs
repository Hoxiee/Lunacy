using Lunacy.Gameplay.Units.Player.Characters.Modules;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Lunacy.Gameplay.Units.Player.Characters.StateMachine.States
{
    public sealed class WalkingState : CharacterState
    {
        private readonly TrailCharacterModule _characterTrail;

        private const float SpeedModifier = 10f;
        
        public WalkingState(CharacterBehaviour character, CharacterStateMachine stateMachine) : base(character, stateMachine)
        {
            _characterTrail = Character.ModuleResolver.Resolve<TrailCharacterModule>();
        }

        internal override void Enter()
        {
            Character.Animator.StartAnimation(CharacterConst.Animations.Walk);
            
            if (Character.BaseStats.EmitTrailIf is CharacterBaseStats.TrailCondition.Always or
                CharacterBaseStats.TrailCondition.OnWalk)
            {
                _characterTrail.EnableTrail();
            }

            Character.Input.actions[CharacterConst.InputActions.Dash].started += OnDash;

            Debug.Log("InWalk");
        }

        internal override void Exit()
        {
            Character.Animator.StopAnimation();

            if (Character.BaseStats.EmitTrailIf is CharacterBaseStats.TrailCondition.Always or
                CharacterBaseStats.TrailCondition.OnWalk)
            {
                _characterTrail.DisableTrail();
            }

            Character.Input.actions[CharacterConst.InputActions.Dash].started -= OnDash;
        }

        internal override void FixedUpdate()
        {
            var velocity = Character.Input.actions[CharacterConst.InputActions.Walk].ReadValue<Vector2>();
            
            Flip(velocity);
            Move(velocity);
            SwitchStateIfStanding(velocity);
        }

        private void Flip(Vector2 velocity)
        {
            if (velocity.x == 0) return;
            
            Character.Flip(velocity.x > 0
                ? CharacterBehaviour.CharacterDirection.Right
                : CharacterBehaviour.CharacterDirection.Left);
            
            // if (Character.Direction == CharacterBehaviour.CharacterDirection.Left)
            // {
                // if (velocity.x > 0) Character.Flip(CharacterBehaviour.CharacterDirection.Right);
            // }
            // else
            // {
                // if (velocity.x < 0) Character.Flip(CharacterBehaviour.CharacterDirection.Left);
            // }
        }

        private void Move(Vector2 velocity)
        {
            Character.Rigidbody.velocity = velocity * (Character.BaseStats.Speed * SpeedModifier);
        }

        private void SwitchStateIfStanding(Vector2 velocity)
        {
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