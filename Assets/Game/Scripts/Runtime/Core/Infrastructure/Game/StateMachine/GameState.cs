namespace Lunacy.Core.Services.Settings.StateMachine
{
    public abstract class GameState
    {
        protected readonly GameRunner GameRunner;
        protected readonly GameStateMachine StateMachine;

        protected GameState(GameRunner gameRunner, GameStateMachine stateMachine)
        {
            GameRunner = gameRunner;
            StateMachine = stateMachine;
        }

        internal abstract void Enter();
        internal abstract void Exit();

        internal virtual void Tick() { }
    }
}