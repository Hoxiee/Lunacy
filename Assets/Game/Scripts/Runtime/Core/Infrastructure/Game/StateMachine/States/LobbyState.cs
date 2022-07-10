using UnityEngine;

namespace Game.Scripts.Runtime.Core.Infrastructure.Game.StateMachine.States
{
    public sealed class LobbyState : GameState
    {
        public LobbyState(GameRunner gameRunner, GameStateMachine stateMachine) : base(gameRunner, stateMachine)
        {
        }

        internal override void Enter()
        {
            Debug.Log("[GAME STATES] Entered to LobbyState.");
        }

        internal override void Exit()
        {
            
        }

    }
}