using Game.Scripts.Runtime.Gameplay.Units.Player.Characters.Data;
using Game.Scripts.Runtime.Gameplay.Units.Player.Characters.Modules;
using Lunacy.Gameplay.Units.Player.Characters;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Scripts.Runtime.Gameplay.Units.Player.Characters.StateMachine.States
{
    public sealed class WalkingState : CharacterState
    {
        private uint _waitInputCounter;
        
        private readonly TrailCharacterModule _characterTrail;
        
        private Vector2 VelocityInput => Character.Input.actions[CharacterConst.InputActions.Walk].ReadValue<Vector2>();

        private const float SpeedModifier = 10f;

        public WalkingState(CharacterBehaviour character, CharacterStateMachine stateMachine) : base(character, stateMachine)
        {
            _characterTrail = Character.ModuleResolver.Resolve<TrailCharacterModule>();
        }

        internal override void Enter()
        {
            Character.Animator.StartAnimation(CharacterConst.Animations.Walk);

            Reset();

            if (Character.BaseStats.Visual.EmitTrailIf is CharacterBaseStats.TrailCondition.Always or
                CharacterBaseStats.TrailCondition.OnWalk)
            {
                _characterTrail.EnableTrail();
            }

            Character.Input.actions[CharacterConst.InputActions.Dash].started += OnDash;
            Character.Input.actions[CharacterConst.InputActions.Attack].started += OnAttack;
        }

        internal override void Exit()
        {
            Character.Animator.StopAnimation();

            if (Character.BaseStats.Visual.EmitTrailIf is CharacterBaseStats.TrailCondition.Always or
                CharacterBaseStats.TrailCondition.OnWalk)
            {
                _characterTrail.DisableTrail();
            }

            Character.Input.actions[CharacterConst.InputActions.Dash].started -= OnDash;
            Character.Input.actions[CharacterConst.InputActions.Attack].started -= OnAttack;
        }

        internal override void FixedUpdate()
        {
            var input = VelocityInput;
            
            Flip(input);
            Move(input);
            SwitchStateIfStanding(input);
        }

        private void OnDash(InputAction.CallbackContext context)
        {
            if (!Character.CanDash) return;
            
            if (VelocityInput.magnitude > 0 && Character.Rigidbody.velocity.magnitude > 0)
            {
                StateMachine.ChangeState(Character.DashingState);
            }
        }

        private void OnAttack(InputAction.CallbackContext context)
        {
            
        }

        private void Flip(Vector2 velocity)
        {
            if (velocity.x == 0) return;

            if (Character.Direction == CharacterBehaviour.CharacterDirection.Left)
            {
                if (velocity.x > 0) Character.Flip(CharacterBehaviour.CharacterDirection.Right);
            }
            else
            {
                if (velocity.x < 0) Character.Flip(CharacterBehaviour.CharacterDirection.Left);
            }
        }

        private void Move(Vector2 velocity)
        {
            Character.Rigidbody.velocity = velocity * (Character.BaseStats.Speed * SpeedModifier);
        }

        private void SwitchStateIfStanding(Vector2 velocity)
        {
            if (velocity.magnitude > 0)
            {
                if (_waitInputCounter > 0) _waitInputCounter = 0;
                
                return;
            }

            _waitInputCounter++;

            if (_waitInputCounter >= 5)
            {
                StateMachine.ChangeState(Character.StandingState);
            }
        }

        private void Reset()
        {
            _waitInputCounter = 0;
            Flip(VelocityInput);
        }
    }
}