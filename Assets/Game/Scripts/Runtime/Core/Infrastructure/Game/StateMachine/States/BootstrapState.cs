using FishNet;
using UnityEngine;

namespace Game.Scripts.Runtime.Core.Infrastructure.Game.StateMachine.States
{
    public sealed class BootstrapState : GameState
    {
        public BootstrapState(GameRunner gameRunner, GameStateMachine stateMachine) : base(gameRunner, stateMachine)
        {
        }

        internal override void Enter()
        {
            Debug.Log("[GAME STATES] Entered to BootstrapState. Game is running");
            
            #if UNITY_DEBUG
            try
            {
                InstanceFinder.ServerManager.StartConnection();
            }
            catch
            {
                // ignored
            }
            #endif
            
            StateMachine.ChangeState(GameRunner.MainMenuState);
        }

        internal override void Exit()
        {
            
        }
    }
}