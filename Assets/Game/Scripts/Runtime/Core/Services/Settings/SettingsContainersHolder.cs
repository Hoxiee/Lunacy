using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Lunacy.Runtime.Core.Services.Settings
{
    public sealed class SettingsContainersHolder
    {
        public IReadOnlyDictionary<Type, SettingsContainer> Containers => _containers;
        
        private readonly Dictionary<Type, SettingsContainer> _containers = new();
        
        public SettingsContainersHolder(IEnumerable<SettingsContainer> containers)
        {
            foreach (var container in containers)
            {
                if (_containers.ContainsKey(container.GetType())) continue;
                
                _containers.Add(container.GetType(), container);
            }
        }
        
        public TContainer Get<TContainer>() where TContainer : SettingsContainer
        {
            return (TContainer) _containers[typeof(TContainer)];
        }
        
        public void InitializeAll()
        {
            foreach (var (key, value) in _containers)
            {
                foreach (var property in key.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                    .Where(t => t.PropertyType.Name == typeof(Setting<>).Name))
                {
                    property.PropertyType.GetMethod("Initialize")!.Invoke(property.GetValue(value), null);
                }
            }
        }
    }
}