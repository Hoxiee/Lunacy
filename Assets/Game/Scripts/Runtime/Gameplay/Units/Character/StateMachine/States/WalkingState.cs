using Game.Scripts.Runtime.Gameplay.Units.Character.Data;
using Game.Scripts.Runtime.Gameplay.Units.Character.Modules;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Scripts.Runtime.Gameplay.Units.Character.StateMachine.States
{
    public sealed class WalkingState : CharacterState
    {
        private byte _waitInputCounter;

        private bool _hasTrail;
        
        private readonly TrailCharacterModule _characterTrail;
        
        private const float SpeedModifier = 10f;

        private Vector2 VelocityInput => Character.Input.actions[CharacterConst.InputActions.Walk].ReadValue<Vector2>();

        public WalkingState(CharacterUnit character, CharacterStateMachine stateMachine) : base(character, stateMachine)
        {
            _characterTrail = Character.ModuleResolver.Resolve<TrailCharacterModule>();
        }

        internal override void Enter()
        {
            CheckFlags();
            
            Character.Animator.StartAnimation(CharacterConst.Animations.Walk);

            if (Character.IsClient)
            {
                Enter_StartTrailIfEnabled();
            }

            if (Character.IsOwner)
            {
                Reset();

                Character.Input.actions[CharacterConst.InputActions.Dash].started += OnDash;
                Character.Input.actions[CharacterConst.InputActions.Attack].started += OnAttack;
            }
        }

        internal override void Exit()
        {
            Character.Animator.StopAnimation();

            if (Character.IsClient)
            {
                Exit_StopTrailIfEnabled();
            }

            if (Character.IsOwner)
            {
                Character.Input.actions[CharacterConst.InputActions.Dash].started -= OnDash;
                Character.Input.actions[CharacterConst.InputActions.Attack].started -= OnAttack;
            }
        }

        internal override void FixedUpdate()
        {
            if (Character.IsOwner)
            {
                var input = VelocityInput;

                Flip(input);
                Move(input);
                SwitchStateIfStanding(input);
            }
        }

        private void CheckFlags()
        {
            _hasTrail = Character.BaseStats.Visual.EmitTrailIf.HasFlag(TrailCondition.Walking);
        }

        private void OnDash(InputAction.CallbackContext context)
        {
            if (!Character.CanDash) return;
            
            if (VelocityInput.magnitude > 0 && Character.Rigidbody.velocity.magnitude > 0)
            {
                Character.ChangeState<DashingState>();
            }
        }

        private void OnAttack(InputAction.CallbackContext context)
        {
            
        }

        private void Flip(Vector2 velocity)
        {
            if (velocity.x == 0) return;

            if (Character.Direction == CharacterUnit.CharacterDirection.Left)
            {
                if (velocity.x > 0) Character.Flip(CharacterUnit.CharacterDirection.Right);
            }
            else
            {
                if (velocity.x < 0) Character.Flip(CharacterUnit.CharacterDirection.Left);
            }
        }

        private void Move(Vector2 velocity)
        {
            Character.Rigidbody.velocity = velocity * (Character.BaseStats.Movement.Speed * SpeedModifier);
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
                Character.ChangeState<StandingState>();
            }
        }

        private void Enter_StartTrailIfEnabled()
        {
            if (_hasTrail)
            {
                _characterTrail.EnableTrail();
            }
        }

        private void Exit_StopTrailIfEnabled()
        {
            if (_hasTrail)
            {
                _characterTrail.DisableTrail();
            }
        }

        private void Reset()
        {
            _waitInputCounter = 0;
            Flip(VelocityInput);
        }
    }
}