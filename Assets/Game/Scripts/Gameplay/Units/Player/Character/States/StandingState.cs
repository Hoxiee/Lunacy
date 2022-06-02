using UnityEngine.InputSystem;

namespace Game.Scripts.Gameplay.Units.Player.Character.States
{
    public sealed class StandingState : State
    {
        public StandingState(CharacterBehaviour character, StateMachine stateMachine) : base(character, stateMachine)
        {
        }

        internal override void Enter()
        {
            base.Enter();

            Character.Animator.StartAnimation("idle");

            Character.Input.actions["attack"].started += OnAttack;
            Character.Input.actions["interact"].started += OnInteract;
            Character.Input.actions["dash"].started += OnDash;
        }

        internal override void Exit()
        {
            base.Exit();
            
            Character.Animator.StopAnimation();
            
            Character.Input.actions["attack"].started -= OnAttack;
            Character.Input.actions["interact"].started -= OnInteract;
            Character.Input.actions["dash"].started -= OnDash;
        }

        internal override void Update()
        {
            base.Update();

            if (Character.Input.actions["walk"].IsPressed())
            {
                StateMachine.ChangeState(Character.WalkingState);
            }
        }

        private void OnAttack(InputAction.CallbackContext obj)
        {
            
        }

        private void OnInteract(InputAction.CallbackContext obj)
        {
            
        }

        private void OnDash(InputAction.CallbackContext obj)
        {
            
        }
    }
}