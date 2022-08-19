using System;
using System.Collections.Generic;
using System.Linq;
using Lunacy.Runtime.Core.Systems.MenuManagement.Factories;
using Sirenix.OdinInspector;
using UnityEngine;
using Zenject;
#if ODIN_INSPECTOR

#endif

namespace Lunacy.Runtime.Core.Systems.MenuManagement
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
        [Header("MENU")]
        [SerializeField] private Menu _startingMenu;
        [SerializeField] private Canvas _canvasUI;
        [SerializeField] private Menu[] _menus;

        private readonly List<Menu> _cachedMenus = new();
        [field: SerializeField] public Menu CurrentMenu { get; private set; }
#endif

        public bool HasLast => _history.Count > 0;
        public IEnumerable<Menu> Menus => _menus;

        private readonly Stack<Menu> _history = new();
        private IMenuFactory _factory;

        [Inject]
        public void Construct(IMenuFactory menuFactory)
        {
            _factory = menuFactory;
        }

        private void Start()
        {
            ShowStartingMenu();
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

        public Menu Show(Menu menu, bool remember = true, bool destroy = false)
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

            return CurrentMenu;
        }

        public Menu Show(string menuName, bool remember = true, bool destroy = false)
        {
            if (string.IsNullOrEmpty(menuName)) return null;

            var menu = _menus.ToList().Find(m => 
                string.Equals(m.GetType().Name, menuName, StringComparison.CurrentCultureIgnoreCase));

            if (menu == null) return null;

            if (CurrentMenu != null)
            {
                if (remember)
                {
                    _history.Push(CurrentMenu);
                }
                
                HideCurrent(destroy);
            }

            ShowOrInstantiate(menu);

            return CurrentMenu;
        }

        public Menu Show(Type menuType, bool remember = true, bool destroy = false)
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

            return CurrentMenu;
        }

        public T Show<T>(bool remember = true, bool destroy = false) where T: Menu
        {
            return (T)Show(typeof(T), remember, destroy);
        }

        public Menu ShowWithoutCaching(Menu menu)
        {
            if (CurrentMenu != null)
            {
                HideCurrent();
            }

            var menuObj = _factory.Create(menu);
            CurrentMenu = menuObj;
            CurrentMenu.Show();

            return CurrentMenu;
        }

        public Menu ShowLast(bool closeIfNot = false, bool destroy = false)
        {
            if (HasLast)
            {
                return Show(_history.Pop().GetType(), false);
            }

            if (!closeIfNot) return null;
            
            _history.Clear();
            
            HideCurrent(destroy);
            
            return null;
        }

        public void ShowStartingMenu()
        {
            if (_startingMenu == null) return;
            
            Show(_startingMenu);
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
    }
}