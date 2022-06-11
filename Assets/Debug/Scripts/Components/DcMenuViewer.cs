using System.Text.RegularExpressions;
using DG.Tweening;
using Kato.MenuManagement;
using Redcode.Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Debug.Scripts.Components
{
    [DisallowMultipleComponent]
    public class DcMenuViewer : MonoBehaviour
    {
        [Header("General")]
        [SerializeField] private InputAction _toggleContainer = new();
        [Space] [SerializeField] private RectTransform _container;
        
        [Header("Components")]
        [SerializeField] private RectTransform _content;
        [SerializeField] private Button _buttonPrefab;
        
        [Header("Additional")]
        [SerializeField] private DcSceneSwitcher _sceneSwitcherContent;

        private MenuViewer _menuViewer;

        private readonly InputAction _inputEscape = new();

        private const float DisabledPosition = 384;

        private void Awake()
        {
            _container.gameObject.SetActive(false);

            _container.anchoredPosition = _container.anchoredPosition.WithX(DisabledPosition);

            _inputEscape.AddBinding("<Keyboard>/escape");

            _inputEscape.Enable();
            _toggleContainer.Enable();

            _inputEscape.started += delegate { Close(); };
            _toggleContainer.performed += delegate { Toggle(); };

            SceneManager.sceneLoaded += delegate
            {
                _menuViewer ??= FindObjectOfType<MenuViewer>();

                ManualButtonsUpdate();
            };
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

        public void Toggle()
        {
            if (!_container.gameObject.activeSelf) Open();
            else Close();
        }

        public void Open()
        {
            CloseAnotherUIs();
            
            _container.gameObject.SetActive(true);

            _container.DOAnchorPosX(0, .25f);
        }

        public void Close()
        {
            var tween = _container.DOAnchorPosX(DisabledPosition, .25f);

            tween.onComplete += () => _container.gameObject.SetActive(false);
        }
        
        public void ManualButtonsUpdate()
        {
            DestroyButtons();
            
            if (_menuViewer == null) return;

            InstantiateButtons();
        }
        
        private void CloseAnotherUIs()
        {
            if (_sceneSwitcherContent.gameObject.activeSelf) _sceneSwitcherContent.Close();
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
            foreach (var button in _content.GetComponentsInChildren<Button>())
            {
                Destroy(button.gameObject);
            }
        }
    }
}