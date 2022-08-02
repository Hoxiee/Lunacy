namespace Game.Scripts.Runtime.Gameplay.Units.Player.Characters.StateMachine
{
    public abstract class CharacterState
    {
        protected readonly CharacterBehaviour Character;
        protected readonly CharacterStateMachine StateMachine;
        
        protected CharacterState(CharacterBehaviour character, CharacterStateMachine stateMachine)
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