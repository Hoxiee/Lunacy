using System;

namespace Game.Scripts.Runtime.Core.Extensions
{
    public struct Observed<T>
    {
        public event Action OnValueChanged;

        public T Value
        {
            get => Value;
            set
            {
                if (Value.Equals(value)) return;
                
                Value = value;
                    
                OnValueChanged?.Invoke();
            }
        }

        public Observed(T value) : this()
        {
            Value = value;
        }

        public void SetValue(T value)
        {
            Value = value;
        }

        public bool SetValue(T value, Func<bool> validation)
        {
            if (!validation.Invoke()) return false;
            
            Value = value;
            
            return true;
        }
    }
}