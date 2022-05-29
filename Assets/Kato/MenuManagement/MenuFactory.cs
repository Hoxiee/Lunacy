using UnityEngine;
using Zenject;

namespace Kato.MenuManagement
{
    public sealed class MenuFactory : IMenuFactory
    {
        private readonly DiContainer _diContainer;

        public MenuFactory(DiContainer diContainer)
        {
            _diContainer = diContainer;
        }
        
        public Menu Create(Menu menu, Canvas canvas)
        {
            return _diContainer.InstantiatePrefabForComponent<Menu>(menu, canvas.transform);
        }
    }
}