using System.Text.RegularExpressions;
using Kato.MenuManagement;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Debug.Scripts.Components
{
    [DisallowMultipleComponent]
    [AddComponentMenu("Kato/DEBUG/Windows/Menu Manager", 38)]
    public class DcMenuManager : MonoBehaviour
    {
        [Header("Components")]
        [SerializeField] private RectTransform content;
        [SerializeField] private Button buttonPrefab;

        private MenuViewer _menuViewer;
        
        private void OnEnable()
        {
            _menuViewer ??= FindObjectOfType<MenuViewer>();
            InstantiateButtons();
        }

        private void OnDisable()
        {
            DestroyButtons();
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

        private void InstantiateButtons()
        {
            if (_menuViewer == null || _menuViewer.Menus == null) return;
            
            foreach (var menu in _menuViewer.Menus)
            {
                var menuButton = Instantiate(buttonPrefab, content.transform);
                menuButton.gameObject.SetActive(true);
                menuButton.GetComponentInChildren<TextMeshProUGUI>()
                    .SetText(Regex.Replace(menu.GetType().Name, @"\B([A-Z])", @" $1")
                        .Replace(" Menu", ""));

                menuButton.onClick.AddListener(() =>
                {
                    if (_menuViewer.CurrentMenu != null && _menuViewer.CurrentMenu.GetType() == menu.GetType())
                    {
                        _menuViewer.CurrentMenu.Hide();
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
            foreach (var button in content.GetComponentsInChildren<Button>())
            {
                Destroy(button.gameObject);
            }
        }
    }
}