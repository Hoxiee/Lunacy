using System;
using Lunacy.Runtime.Core.Utility.Prefs;
using UnityEngine;

namespace Lunacy.Runtime.Core.Services.Settings
{
    [Serializable]
    public struct Setting<T> : IDisposable
    {
        [SerializeField] private T _value;

        private string _prefKey;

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

        public Setting(string pref, Action<T> callback) : this()
        {
            _prefKey = $"Settings.{pref}";
            
            OnValueChanged += callback;
        }

        public Setting(string pref, T value) : this()
        {
            _prefKey = $"Settings.{pref}";
            _value = value;
        }

        public Setting(string pref, T value, Action<T> callback) : this()
        {
            _prefKey = $"Settings.{pref}";
            _value = value;

            OnValueChanged += callback;
        }

        public void Dispose()
        {
            OnValueChanged = null;
        }

        public void Save()
        {
            LunacyPrefs.Set(_prefKey, _value);
        }

        public void Load()
        {
            LunacyPrefs.Get(_prefKey, _value);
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