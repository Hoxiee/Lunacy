using UnityEngine;
using Zenject;

namespace Lunacy.Runtime.Core.Systems.MenuManagement.Factories
{
    public sealed class DiMenuFactory : IMenuFactory
    {
        private readonly DiContainer _diContainer;
        private readonly Canvas _canvas;
            
        public DiMenuFactory(DiContainer diContainer, Canvas canvas)
        {
            _diContainer = diContainer;
            _canvas = canvas;
        }
        
        public Menu Create(Menu menu)
        {
            return _diContainer.InstantiatePrefabForComponent<Menu>(menu, _canvas.transform);
        }
    }
}