namespace Lunacy.Runtime.Gameplay.Entities.Units.Character.StateMachine
{
    public abstract class CharacterState
    {
        protected readonly CharacterUnit Character;
        protected readonly CharacterStateMachine StateMachine;
        
        protected CharacterState(CharacterUnit character, CharacterStateMachine stateMachine)
        {
            Character = character;
            StateMachine = stateMachine;
        }
        
        internal abstract void Enter();
        internal abstract void Exit();

        internal virtual void Update() {}
        internal virtual void FixedUpdate() {}
        internal virtual void LateUpdate() {}
    }
}