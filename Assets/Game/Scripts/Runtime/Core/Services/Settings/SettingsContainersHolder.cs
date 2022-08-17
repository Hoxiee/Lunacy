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
        
        public void LoadAll()
        {
            foreach (var container in _containers)
            {
                container.Value.Load();
            }
        }
        
        public void SaveAll()
        {
            foreach (var container in _containers)
            {
                container.Value.Save();
            }
        }
        
        public void Load<TContainer>() where TContainer : SettingsContainer
        {
            if (!_containers.ContainsKey(typeof(TContainer))) return;
            
            _containers[typeof(TContainer)].Load();
        }
        
        public void Save<TContainer>() where TContainer : SettingsContainer
        {
            if (!_containers.ContainsKey(typeof(TContainer))) return;
            
            _containers[typeof(TContainer)].Save();
        }
    }
}