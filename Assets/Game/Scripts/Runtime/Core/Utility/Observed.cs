using System;
using UnityEngine;

namespace Lunacy.Runtime.Core.Utility
{
    [Serializable]
    public struct Observed<T>
    {
        [SerializeField] private T _value;
        
        public event Action OnValueChanged;

        public T Value
        {
            get => _value;
            set
            {
                if (_value.Equals(value)) return;
                
                _value = value;
                    
                OnValueChanged?.Invoke();
            }
        }

        public Observed(T value) : this()
        {
            _value = value;
        }

        public void SetValue(T value)
        {
            _value = value;
        }

        public bool SetValue(T value, Func<bool> validation)
        {
            if (!validation.Invoke()) return false;
            
            _value = value;
            
            return true;
        }
    }
}