using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Game.Scripts.Runtime.Gameplay.Units.Player.Characters.StateMachine.States;

namespace Game.Scripts.Runtime.Gameplay.Units.Player.Characters.StateMachine
{
    public sealed class CharacterStateMachine : IDisposable
    {
        internal CharacterState CurrentState { get; private set; }
        internal CharacterState PreviousState { get; private set; }
        
        internal Dictionary<Type, CharacterState> States { get; private set; }
        
        private bool _initialized;
        
        internal void Init(CharacterBehaviour character, StateMask states)
        {
            var stateTypes = Assembly
                .GetExecutingAssembly()
                .GetTypes()
                .Where(t => t.IsClass && !t.IsAbstract && t.IsSubclassOf(typeof(CharacterState)))
                .ToArray();
            
            States = new Dictionary<Type, CharacterState>
            {
                [typeof(StandingState)] = new StandingState(character, this)
            };
            
            if (states != StateMask.StandingOnly) 
            {
                foreach (var state in stateTypes)
                {
                    if (state == typeof(StandingState)) continue;

                    if (states.HasFlag(Enum.Parse<StateMask>(state.Name.Replace("State", ""))))
                    {
                        States.Add(state, (CharacterState) Activator.CreateInstance(state, character, this));
                    }
                }
            }
            
            CurrentState = States[typeof(StandingState)];
            CurrentState.Enter();
            
            _initialized = true;
        }

        internal void ChangeState<TState>() where TState : CharacterState
        {
            ChangeState(typeof(TState));
        }

        internal void ChangeState(Type newState)
        {
            if (!_initialized) return;
            if (!States.ContainsKey(newState)) return;
            
            CurrentState?.Exit();
            PreviousState = CurrentState;
            CurrentState = States[newState];
            CurrentState.Enter();
        }
        
        internal void ChangeState(CharacterState newState)
        {
            if (!_initialized) return;

            CurrentState?.Exit();
            PreviousState = CurrentState;
            CurrentState = newState;
            CurrentState.Enter();
        }
        
        public void Dispose()
        {
            CurrentState?.Exit();
        }
        
        [Flags]
        public enum StateMask : uint
        {
            StandingOnly = 0,
            Standing = 1,
            Walking = 1 << 1,
            Dashing = 1 << 2,
            Death = 1 << 3,
            Attack = 1 << 4,
            Interaction = 1 << 5,
        }
    }
}