using UnityEngine.InputSystem;

namespace Lunacy.Gameplay.Units.Player.Characters.States
{
    public sealed class StandingState : State
    {
        public StandingState(CharacterBehaviour character, StateMachine stateMachine) : base(character, stateMachine)
        {
        }

        internal override void Enter()
        {
            base.Enter();

            Character.Animator.StartAnimation(CharacterConst.IdleAnimation);

            Character.Input.actions[CharacterConst.AttackAction].started += OnAttack;
            Character.Input.actions[CharacterConst.InteractAction].started += OnInteract;
            Character.Input.actions[CharacterConst.DashAction].started += OnDash;
        }

        internal override void Exit()
        {
            base.Exit();
            
            Character.Animator.StopAnimation();
            
            Character.Input.actions[CharacterConst.AttackAction].started -= OnAttack;
            Character.Input.actions[CharacterConst.InteractAction].started -= OnInteract;
            Character.Input.actions[CharacterConst.DashAction].started -= OnDash;
        }

        internal override void Update()
        {
            if (Character.Input.actions[CharacterConst.WalkAction].IsPressed())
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