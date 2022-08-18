using System;
using System.Collections.Generic;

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
            foreach (var container in _containers)
            {
                container.Value.Initialize();
            }
        }
    }
}