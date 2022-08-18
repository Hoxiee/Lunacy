using System;
using Kato.PlayerPrefs;
using UnityEngine;

namespace Lunacy.Runtime.Core.Services.Settings
{
    [Serializable]
    public sealed class Setting<T>
    {
        [SerializeField] private T _value;

        public event Action<T> OnValueChanged;

        public string SaveKey;
        public T Value
        {
            get => _value;
            set
            {
                if (_validator != null)
                {
                    if (!_validator.Invoke(value)) return;
                }

                _value = value;
                
                Save();

                OnValueChanged?.Invoke(_value);
            }
        }
        
        private Func<T, bool> _validator;
        
        public Setting(string key)
        {
            SaveKey = $"Settings.{key}";
            _validator = null;
        }
        
        public Setting(string key, T value)
        {
            SaveKey = $"Settings.{key}";
            _value = value;
            _validator = null;
        }
        
        public void Save()
        {
            LunacyPrefs.Set(SaveKey, Value);
        }
        
        public void Load(T defaultValue = default)
        {
            Value = LunacyPrefs.Get(SaveKey, defaultValue);
        }
        
        public void Initialize()
        {
            if (!LunacyPrefs.HasKey(SaveKey) && !Value.Equals(default))
            {
                Save();
            }
            else
            {
                Load();
            }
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