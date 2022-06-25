using UnityEngine;

namespace Lunacy.Core.Services.Settings.StateMachine.States
{
    public sealed class BootstrapState : GameState
    {
        public BootstrapState(GameRunner gameRunner, GameStateMachine stateMachine) : base(gameRunner, stateMachine)
        {
        }

        internal override void Enter()
        {
            Debug.Log("[GAME STATES] Entered to BootstrapState. Game is running");
            
            #if UNITY_EDITOR
            if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "BootstrapScene")
            {
                UnityEngine.SceneManagement.SceneManager.LoadScene("BootstrapScene");
            }
            #endif
            
            StateMachine.ChangeState(GameRunner.MainMenuState);
        }

        internal override void Exit()
        {
            
        }

        internal override void Tick()
        {
            if (Input.GetKeyDown(KeyCode.RightAlt))
            {
                StateMachine.ChangeState(GameRunner.MainMenuState);
            } 
        }
    }
}