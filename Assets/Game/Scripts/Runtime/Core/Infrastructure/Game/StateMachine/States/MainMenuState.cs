using UnityEngine;

namespace Game.Scripts.Runtime.Core.Infrastructure.Game.StateMachine.States
{
    public sealed class MainMenuState : GameState
    {
        private readonly SceneLoader _sceneLoader;
        
        public MainMenuState(GameRunner gameRunner, GameStateMachine stateMachine, SceneLoader sceneLoader) 
            : base(gameRunner, stateMachine)
        {
            _sceneLoader = sceneLoader;
        }

        internal override void Enter()
        {
            Debug.Log("[GAME STATES] Entered to MainMenuState");
            
            _sceneLoader.LoadSceneAsync("MainMenuScene", delay: 0);
        }

        internal override void Exit()
        {
            
        }
    }
}