using System.Collections.Generic;
using UnityEngine;

namespace Game.Scripts.Runtime.Core.Infrastructure.Game.StateMachine.States
{
    public sealed class GameplayState : GameState
    {
        private GameMode _gameMode = GameMode.Default;
        private List<GameObject> _gameObjects = new();

        private readonly SceneLoader _sceneLoader;

        public GameplayState(GameRunner gameRunner, GameStateMachine stateMachine, SceneLoader sceneLoader) 
            : base(gameRunner, stateMachine)
        {
            _sceneLoader = sceneLoader;
        }

        internal override void Enter()
        {
            Debug.Log($"[GAME STATES] Entered to GameplayState with {_gameMode.ToString()} game mode");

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