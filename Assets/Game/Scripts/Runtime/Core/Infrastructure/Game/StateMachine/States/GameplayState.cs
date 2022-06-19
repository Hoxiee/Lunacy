using UnityEngine;
using UnityEngine.SceneManagement;

namespace Lunacy.Core.Infrastructure.Game.StateMachine.States
{
    public sealed class GameplayState : GameState
    {
        private GameMode _gameMode;
        
        public GameplayState(GameRunner gameRunner, GameStateMachine stateMachine) : base(gameRunner, stateMachine)
        {
        }

        internal override void Enter()
        {
            Debug.Log($"[GAME STATES] Entered to GameplayState with {_gameMode.ToString()} game mode");
            
            SceneManager.LoadScene("GameplayScene", LoadSceneMode.Single);

            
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