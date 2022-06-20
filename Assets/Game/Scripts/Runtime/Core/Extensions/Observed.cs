using System;

namespace Lunacy.Core.Extensions
{
    public sealed class Observed<T>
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

        public Observed(T value)
        {
            Value = value;
        }
    }
}