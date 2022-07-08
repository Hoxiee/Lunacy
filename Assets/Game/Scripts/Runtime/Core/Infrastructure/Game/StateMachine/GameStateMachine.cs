using System;

namespace Game.Scripts.Runtime.Core.Infrastructure.Game.StateMachine
{
    public sealed class GameStateMachine : IDisposable
    {
        internal GameState CurrentState { get; private set; }

        public GameStateMachine()
        {
        }

        public GameStateMachine(GameState initState)
        {
            Initialize(initState);
        }

        internal void Initialize(GameState initState)
        {
            CurrentState = initState;
            CurrentState.Enter();
        }

        internal void ChangeState(GameState newState)
        {
            CurrentState?.Exit();
            CurrentState = newState;
            CurrentState.Enter();
        }

        public void Dispose()
        {
            CurrentState?.Exit();
        }
    }
}