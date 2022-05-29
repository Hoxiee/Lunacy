using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using UnityEngine;
using Zenject;
#if ODIN_INSPECTOR
using Sirenix.OdinInspector;
#endif

namespace Kato.MenuManagement
{
    [AddComponentMenu("Kato/UI/Menu/Menu Switcher", 38)]
    public class MenuSwitcher : MonoBehaviour
    {
#if ODIN_INSPECTOR
        [FoldoutGroup("MENU"), ShowInInspector, ReadOnly] public Menu CurrentMenu { get; private set; }
        [FoldoutGroup("MENU"), SerializeField] private Menu _startingMenu;
        [FoldoutGroup("MENU"), SerializeField] private Canvas _canvasUI;
        [FoldoutGroup("MENU"), SerializeField] private Menu[] _menus;

        [FoldoutGroup("DIALOG"), SerializeField] private Dialog.Dialog dialog;
#else
        [field: Header("MENU")]
        [field: SerializeField] public Menu CurrentMenu { get; private set; }
        [Space]
        [SerializeField] private Menu _startingMenu;
        [SerializeField] private Canvas _canvasUI;
        [SerializeField] private Menu[] _menus;

        [Header("DIALOG")]
        [SerializeField] private Dialog.Dialog dialog;
#endif

        public bool HasLast => _history.Count > 0;
        public IEnumerable<Menu> Menus => _menus;

        private readonly List<Menu> _cachedMenus = new();
        private readonly Stack<Menu> _history = new();
        private Dialog.Dialog _cachedDialog;
        private IMenuFactory _menuFactory;

        [Inject]
        public void Construct(IMenuFactory menuFactory)
        {
            _menuFactory = menuFactory;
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

        public void Show<T>(bool remember = true) where T: Menu
        {
            foreach (var menu in _menus)
            {
                if (menu is not T) continue;

                if (CurrentMenu != null)
                {
                    if (remember)
                    {
                        _history.Push(CurrentMenu);
                    }

                    CurrentMenu.Hide();
                }

                ShowOrInstantiate(menu);
            }
        }

        public void Show(Menu menu, bool remember = true)
        {
            if (CurrentMenu != null)
            {
                if (remember)
                {
                    _history.Push(CurrentMenu);
                }

                CurrentMenu.Hide();
            }
            
            ShowOrInstantiate(menu);
        }

        public bool Show(string menuName, bool remember = true)
        {
            if (string.IsNullOrEmpty(menuName)) return false;

            var menu = _menus.ToList().Find(m => 
                string.Equals(m.GetType().Name, menuName, StringComparison.CurrentCultureIgnoreCase));

            if (menu == null) return false;

            if (CurrentMenu != null)
            {
                if (remember)
                {
                    _history.Push(CurrentMenu);
                }
                
                CurrentMenu.Hide();
            }

            ShowOrInstantiate(menu);

            return true;
        }

        public void ShowLast(bool closeIfNot = false)
        {
            if (HasLast)
            {
                Show(_history.Pop(), false);
                return;
            }

            if (!closeIfNot) return;
            
            _history.Clear();
            CurrentMenu.Hide();
        }

        public void Hide()
        {
            if (CurrentMenu == null) return;
            
            CurrentMenu.Hide();
            CurrentMenu = null;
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
                // var menuObj = Instantiate(menu, _canvasUI.transform);
                // var menuObj = _diContainer.InstantiatePrefabForComponent<Menu>(menu, _canvasUI.transform);
                var menuObj = _menuFactory.Create(menu, _canvasUI);
                _cachedMenus.Add(menuObj);

                CurrentMenu = menuObj;
                CurrentMenu.Show();
            }
        }

        #region DIALOG

        // TODO: Move to own class
        public void ShowDialog(Dialog.Dialog.DialogData data)
        {
            if (_cachedDialog != null)
            {
                Destroy(_cachedDialog.gameObject);
            }
            
            _cachedDialog = Instantiate(dialog, _canvasUI.transform);
            _cachedDialog.Init(data);
            
            _cachedDialog.transform.localScale = Vector3.zero;
            _cachedDialog.transform.DOScale(Vector3.one, 0.2f);
        }

        public void CloseDialog()
        {
            Destroy(_cachedDialog.gameObject);
        }

        #endregion
    }
}