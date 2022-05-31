using Game.Scripts.Gameplay.Units.Player.Character;

namespace Game.Scripts.Gameplay.Units.Player
{
    public abstract class State
    {
        protected readonly CharacterBehaviour Character;
        protected readonly StateMachine StateMachine;

        protected State(CharacterBehaviour character, StateMachine stateMachine)
        {
            Character = character;
            StateMachine = stateMachine;
        }

        internal virtual void Enter() {}
        internal virtual void Exit() {}
        internal virtual void Update() {}
        internal virtual void FixedUpdate() {}
    }
}