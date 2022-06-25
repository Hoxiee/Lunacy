using UnityEngine;

namespace Lunacy.Core.Services.Settings.StateMachine.States
{
    public sealed class LobbyState : GameState
    {
        private readonly SceneLoader _sceneLoader;

        public LobbyState(GameRunner gameRunner, GameStateMachine stateMachine, SceneLoader sceneLoader) 
            : base(gameRunner, stateMachine)
        {
            _sceneLoader = sceneLoader;
        }

        internal override void Enter()
        {
            Debug.Log("[GAME STATES] Entered to LobbyState");

            _sceneLoader.LoadSceneAsync("LobbyScene", delay: 0);
        }

        internal override void Exit()
        {
            
        }

        // TODO: Remove after debugging
        internal override void Tick()
        {
            
        }
    }
}