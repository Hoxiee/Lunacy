using System.Text.RegularExpressions;
using Kato.MenuManagement;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Kato._Debug.Components
{
    [DisallowMultipleComponent]
    [AddComponentMenu("Kato/DEBUG/Windows/Menu Manager", 38)]
    public class DcMenuManager : MonoBehaviour
    {
        [Header("Components")]
        [SerializeField] private RectTransform content;
        [SerializeField] private Button buttonPrefab;

        private MenuSwitcher _menuSwitcher;
        
        private void OnEnable()
        {
            _menuSwitcher ??= FindObjectOfType<MenuSwitcher>();
            InstantiateButtons();
        }

        private void OnDisable()
        {
            DestroyButtons();
        }

        public void Button_CloseMenu()
        {
            if (_menuSwitcher != null)
            {
                if (_menuSwitcher.CurrentMenu == null) return;
                
                _menuSwitcher.CurrentMenu.Hide();
            }
        }

        public void Button_LastMenu()
        {
            if (_menuSwitcher != null && _menuSwitcher.HasLast)
            {
                _menuSwitcher.ShowLast();
            }
        }

        private void InstantiateButtons()
        {
            if (_menuSwitcher == null || _menuSwitcher.Menus == null) return;
            
            foreach (var menu in _menuSwitcher.Menus)
            {
                var menuButton = Instantiate(buttonPrefab, content.transform);
                menuButton.gameObject.SetActive(true);
                menuButton.GetComponentInChildren<TextMeshProUGUI>()
                    .SetText(Regex.Replace(menu.GetType().Name, @"\B([A-Z])", @" $1")
                        .Replace(" Menu", ""));

                menuButton.onClick.AddListener(() =>
                {
                    if (_menuSwitcher.CurrentMenu != null && _menuSwitcher.CurrentMenu.GetType() == menu.GetType())
                    {
                        _menuSwitcher.CurrentMenu.Hide();
                    }
                    else
                    {
                        _menuSwitcher.Show(menu);
                    }
                });
            }
        }

        private void DestroyButtons()
        {
            foreach (var button in content.GetComponentsInChildren<Button>())
            {
                Destroy(button.gameObject);
            }
        }
    }
}