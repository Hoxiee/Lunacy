using System;
using UnityEngine;

namespace Lunacy.Runtime.Core.Services.Settings
{
    [Serializable]
    public struct Setting<T> : IDisposable
    {
        [SerializeField] private T _value;

        private event Action<T> OnValueChanged;

        public T Value
        {
            get => _value;
            set
            {
                if (_value.Equals(value)) return;

                _value = value;

                OnValueChanged?.Invoke(_value);
            }
        }

        public Setting(Action<T> callback) : this()
        {
            OnValueChanged += callback;
        }

        public Setting(T value) : this()
        {
            _value = value;
        }

        public Setting(T value, Action<T> callback) : this()
        {
            _value = value;

            OnValueChanged += callback;
        }

        public void Dispose()
        {
            OnValueChanged = null;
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

        public override string ToString()
        {
            return Value as string;
        }
    }
}