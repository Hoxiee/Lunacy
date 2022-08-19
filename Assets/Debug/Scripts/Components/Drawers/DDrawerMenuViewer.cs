using System.Text.RegularExpressions;
using Lunacy.Runtime.Core.Systems.MenuManagement;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LunacyDebug.Components.Drawers
{
    public sealed class DDrawerMenuViewer : DebugDrawer
    {
        [FoldoutGroup("Components")] [SerializeField] private RectTransform _content;
        [FoldoutGroup("Components")] [SerializeField] private Button _buttonPrefab;

        private MenuViewer _menuViewer;

        public override void Init()
        {
            SceneManager.activeSceneChanged += delegate
            {
                _menuViewer = null;

                ManualButtonsUpdate();
            };
        }

        public override void OnOpen()
        {
            if (_menuViewer != null) return;
            
            _menuViewer = FindObjectOfType<MenuViewer>();

            ManualButtonsUpdate();
        }

        public void Button_CloseMenu()
        {
            if (_menuViewer != null)
            {
                if (_menuViewer.CurrentMenu == null) return;
                
                _menuViewer.CurrentMenu.Hide();
            }
        }

        public void Button_LastMenu()
        {
            if (_menuViewer != null && _menuViewer.HasLast)
            {
                _menuViewer.ShowLast();
            }
        }

        public void ManualButtonsUpdate()
        {
            DestroyButtons();
            
            if (_menuViewer == null) return;

            InstantiateButtons();
        }

        private void InstantiateButtons()
        {
            if (_menuViewer == null || _menuViewer.Menus == null) return;
            
            foreach (var menu in _menuViewer.Menus)
            {
                var menuButton = Instantiate(_buttonPrefab, _content.transform);
                menuButton.gameObject.SetActive(true);

                menuButton.GetComponentInChildren<TextMeshProUGUI>()
                    .SetText(Regex
                        .Replace(menu.GetType().Name, @"\B([A-Z])", @" $1")
                        .Replace(" Menu", ""));

                menuButton.onClick.AddListener(() =>
                {
                    if (_menuViewer.CurrentMenu != null && _menuViewer.CurrentMenu.GetType() == menu.GetType())
                    {
                        _menuViewer.HideCurrent();
                    }
                    else
                    {
                        _menuViewer.Show(menu);
                    }
                });
            }
        }

        private void DestroyButtons()
        {
            var buttons = _content.GetComponentsInChildren<Button>();

            if (buttons == null) return;

            foreach (var button in buttons)
            {
                Destroy(button.gameObject);
            }
        }
    }
}