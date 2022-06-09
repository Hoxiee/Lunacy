using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zenject;
#if ODIN_INSPECTOR
using Sirenix.OdinInspector;
#endif

namespace Kato.MenuManagement
{
    [AddComponentMenu("Kato/UI/Menu/Menu Viewer", 38)]
    public sealed class MenuViewer : MonoBehaviour
    {
#if ODIN_INSPECTOR
        [SerializeField] private Menu _startingMenu;
        [SerializeField] private Menu[] _menus;
        
        [ShowInInspector, ReadOnly] private readonly List<Menu> _cachedMenus = new();
        [ShowInInspector, ReadOnly] public Menu CurrentMenu { get; private set; }
#else
        [field: Header("MENU")]
        [SerializeField] private Menu _startingMenu;
        [SerializeField] private Canvas _canvasUI;
        [SerializeField] private Menu[] _menus;

        private readonly List<Menu> _cachedMenus = new();
        [field: SerializeField] public Menu CurrentMenu { get; private set; }
#endif

        public bool HasLast => _history.Count > 0;
        public IEnumerable<Menu> Menus => _menus;

        private readonly Stack<Menu> _history = new();
        private Factory _factory;

        [Inject]
        public void Construct(Factory menuFactory)
        {
            _factory = menuFactory;
        }

        private void Start()
        {
            if (_startingMenu != null)
            {
                Show(_startingMenu);
            }
        }

        private void Update()
        {
            if (CurrentMenu == null) return;

            if (CurrentMenu.gameObject.activeSelf == false)
            {
                CurrentMenu = null;
            }
        }

        public T GetMenu<T>() where T : Menu
        {
            foreach (var menu in _menus)
            {
                if (menu is T tMenu)
                {
                    return tMenu;
                }
            }

            return null;
        }

        public void Show(Menu menu, bool remember = true, bool destroy = false)
        {
            if (CurrentMenu != null)
            {
                if (remember)
                {
                    _history.Push(CurrentMenu);
                }

                HideCurrent(destroy);
            }
            
            ShowOrInstantiate(menu);
        }

        public void Show(string menuName, bool remember = true, bool destroy = false)
        {
            if (string.IsNullOrEmpty(menuName)) return;

            var menu = _menus.ToList().Find(m => 
                string.Equals(m.GetType().Name, menuName, StringComparison.CurrentCultureIgnoreCase));

            if (menu == null) return;

            if (CurrentMenu != null)
            {
                if (remember)
                {
                    _history.Push(CurrentMenu);
                }
                
                HideCurrent(destroy);
            }

            ShowOrInstantiate(menu);
        }

        public void Show(Type menuType, bool remember = true, bool destroy = false)
        {
            foreach (var menu in _menus)
            {
                if (menu.GetType() != menuType) continue;

                if (CurrentMenu != null)
                {
                    if (remember)
                    {
                        _history.Push(CurrentMenu);
                    }

                    HideCurrent(destroy);
                }

                ShowOrInstantiate(menu);
            }
        }

        public void Show<T>(bool remember = true, bool destroy = false) where T: Menu
        {
            Show(typeof(T), remember, destroy);
        }

        public void ShowLast(bool closeIfNot = false, bool destroy = false)
        {
            if (HasLast)
            {
                Show(_history.Pop().GetType(), false);

                return;
            }

            if (!closeIfNot) return;
            
            _history.Clear();
            
            HideCurrent(destroy);
        }

        public void HideCurrent(bool destroy = false)
        {
            if (CurrentMenu == null) return;

            if (destroy)
            {
                CurrentMenu.Hide();
                _cachedMenus.Remove(CurrentMenu);
                Destroy(CurrentMenu.gameObject);
                CurrentMenu = null;
            }
            else
            {
                CurrentMenu.Hide();
                CurrentMenu = null;
            }
        }

        private void ShowOrInstantiate(Menu menu)
        {
            if (_cachedMenus.Exists(obj => obj.GetType() == menu.GetType()))
            {
                CurrentMenu = _cachedMenus.First(menuObj => menuObj.GetType() == menu.GetType());
                CurrentMenu.Show();
            }
            else
            {
                var menuObj = _factory.Create(menu);
                _cachedMenus.Add(menuObj);

                CurrentMenu = menuObj;
                CurrentMenu.Show();
            }
        }

        // ReSharper disable once ClassNeverInstantiated.Global
        public sealed class Factory
        {
            private readonly DiContainer _diContainer;
            private readonly Canvas _canvas;
            
            public Factory(DiContainer diContainer, Canvas canvas)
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
}