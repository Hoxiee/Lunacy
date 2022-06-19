using UnityEngine;

namespace Lunacy.Core.Infrastructure.Game.StateMachine.States
{
    public sealed class MainMenuState : GameState
    {
        public MainMenuState(GameRunner gameRunner, GameStateMachine stateMachine) : base(gameRunner, stateMachine)
        {
        }

        internal override void Enter()
        {
            Debug.Log("[GAME STATES] Entered to MainMenuState");
        }

        internal override void Exit()
        {
            
        }
    }
}