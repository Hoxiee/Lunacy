using UnityEngine;
using UnityEngine.SceneManagement;

namespace Lunacy.Core.Infrastructure.Game.StateMachine.States
{
    public sealed class LobbyState : GameState
    {
        public LobbyState(GameRunner gameRunner, GameStateMachine stateMachine) : base(gameRunner, stateMachine)
        {
        }

        internal override void Enter()
        {
            Debug.Log("[GAME STATES] Entered to LobbyState");

            SceneManager.LoadScene("LobbyScene", LoadSceneMode.Single);
        }

        internal override void Exit()
        {
            
        }
    }
}