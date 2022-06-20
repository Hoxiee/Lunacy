using UnityEngine;

namespace Lunacy.Core.Infrastructure.Game.StateMachine.States
{
    public sealed class BootstrapState : GameState
    {
        public BootstrapState(GameRunner gameRunner, GameStateMachine stateMachine) : base(gameRunner, stateMachine)
        {
        }

        internal override void Enter()
        {
            Debug.Log("[GAME STATES] Entered to BootstrapState");
            Debug.Log("[GAME STATES] Game booted");
            
            StateMachine.ChangeState(GameRunner.MainMenuState);
        }

        internal override void Exit()
        {
            
        }
    }
}