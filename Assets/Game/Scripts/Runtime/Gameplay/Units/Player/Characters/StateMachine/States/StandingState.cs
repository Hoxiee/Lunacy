using Game.Scripts.Runtime.Gameplay.Units.Player.Characters.Data;
using UnityEngine.InputSystem;

namespace Game.Scripts.Runtime.Gameplay.Units.Player.Characters.StateMachine.States
{
    public sealed class StandingState : CharacterState
    {
        public StandingState(CharacterBehaviour character, CharacterStateMachine stateMachine) : base(character, stateMachine)
        {
        }

        internal override void Enter()
        {
            Character.Animator.StartAnimation(CharacterConst.Animations.Idle);

            if (Character.IsOwner)
            {
                Character.Input.actions[CharacterConst.InputActions.Attack].started += OnAttack;
                Character.Input.actions[CharacterConst.InputActions.Interact].started += OnInteract;
                Character.Input.actions[CharacterConst.InputActions.Dash].started += OnDash;
            }
        }

        internal override void Exit()
        {
            Character.Animator.StopAnimation();

            if (Character.IsOwner)
            {
                Character.Input.actions[CharacterConst.InputActions.Attack].started -= OnAttack;
                Character.Input.actions[CharacterConst.InputActions.Interact].started -= OnInteract;
                Character.Input.actions[CharacterConst.InputActions.Dash].started -= OnDash;
            }
        }

        internal override void Update()
        {
            if (Character.IsOwner)
            {
                if (Character.Input.actions[CharacterConst.InputActions.Walk].IsPressed())
                {
                    Character.ChangeState(CharacterBehaviour.State.Walking);
                }
            }
        }

        private void OnAttack(InputAction.CallbackContext context)
        {
            
        }

        private void OnInteract(InputAction.CallbackContext context)
        {
            
        }

        private void OnDash(InputAction.CallbackContext context)
        {
            if (!Character.CanDash) return;
            
            Character.ChangeState(CharacterBehaviour.State.Dashing);
        }
    }
}