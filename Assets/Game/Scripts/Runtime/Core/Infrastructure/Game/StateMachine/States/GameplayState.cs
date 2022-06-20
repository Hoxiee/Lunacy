using UnityEngine;

namespace Lunacy.Core.Infrastructure.Game.StateMachine.States
{
    public sealed class GameplayState : GameState
    {
        private GameMode _gameMode;

        private readonly SceneLoader _sceneLoader;

        public GameplayState(GameRunner gameRunner, GameStateMachine stateMachine, SceneLoader sceneLoader) 
            : base(gameRunner, stateMachine)
        {
            _sceneLoader = sceneLoader;
        }

        internal override void Enter()
        {
            Debug.Log($"[GAME STATES] Entered to GameplayState with {_gameMode.ToString()} game mode");
            
            // SceneManager.LoadScene("GameplayScene", LoadSceneMode.Single);
            _sceneLoader.LoadSceneAsync("GameplayScene", delay: 0);
        }

        internal override void Exit()
        {
            
        }

        public GameplayState WithGameMode(GameMode gameMode)
        {
            _gameMode = gameMode;
            
            return this;
        }
    }
}