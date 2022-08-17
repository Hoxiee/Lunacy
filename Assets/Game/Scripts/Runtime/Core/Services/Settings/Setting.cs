using System;
using Kato.PlayerPrefs;
using UnityEngine;

namespace Lunacy.Runtime.Core.Services.Settings
{
    [Serializable]
    public struct Setting<T> : IDisposable
    {
        [SerializeField] private T _value;

        public event Action<T> OnValueChanged;
        
        public T Value
        {
            get => _value;
            set
            {
                if (_value.Equals(value)) return;
                if (_validator != null && !_validator.Invoke(value)) return;

                _value = value;

                OnValueChanged?.Invoke(_value);
            }
        }
        
        private string _saveKey;
        private Func<T, bool> _validator;

        public Setting(string key) : this()
        {
            _saveKey = key;
        }
        
        public Setting(string key, T value) : this()
        {
            _saveKey = key;
            _value = value;
        }

        public void Dispose()
        {
            OnValueChanged = null;
        }
        
        public void Save()
        {
            // SaveGame.Save($"Settings.{_saveKey}", _value);
            LunacyPrefs.Set($"Settings.{_saveKey}", _value);
        }

        public void Load()
        {
            // Value = SaveGame.Load($"Settings.{_saveKey}", default(T));
            Value = LunacyPrefs.Get($"Settings.{_saveKey}", default(T));
        }

        public void SetValue(T value)
        {
            Value = value;
        }

        public void AddValidator(Func<T, bool> validator)
        {
            _validator = validator;
        }

        public void RemoveValidator()
        {
            _validator = null;
        }

        public override string ToString()
        {
            return Value as string;
        }
    }
}