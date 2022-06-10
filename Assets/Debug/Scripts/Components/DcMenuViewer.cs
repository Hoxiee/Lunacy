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
        [SerializeField] private InputAction _toggleViewer = new();
        [SerializeField] private InputAction _toggleControl = new();
        [Space]
        [SerializeField] private RectTransform _viewerContainer;
        [SerializeField] private RectTransform _controlContainer;
        
        [Header("Components")]
        [SerializeField] private RectTransform _content;
        [SerializeField] private Button _buttonPrefab;
        
        private MenuViewer _menuViewer;
        
        private readonly InputAction _inputEscape = new();

        private const float DisabledPosition = 384;

        private void Awake()
        {
            _viewerContainer.gameObject.SetActive(false);
            _controlContainer.gameObject.SetActive(false);

            _viewerContainer.anchoredPosition = _viewerContainer.anchoredPosition.WithX(DisabledPosition);
            _controlContainer.anchoredPosition = _controlContainer.anchoredPosition.WithX(DisabledPosition);

            _inputEscape.AddBinding("<Keyboard>/escape");

            _inputEscape.Enable();
            _toggleViewer.Enable();
            _toggleControl.Enable();

            _inputEscape.started += delegate { Close(); };
            _toggleViewer.performed += delegate { Toggle(); };
            _toggleControl.performed += delegate { Toggle(false); };

            SceneManager.sceneLoaded += delegate
            {
                _menuViewer ??= FindObjectOfType<MenuViewer>();

                ManualButtonsUpdate();
            };
        }

        public void Toggle(bool full = true)
        {
            if (full)
            {
                if (!_viewerContainer.gameObject.activeSelf) OpenFull();
                else Close();
            }
            else
            {
                if (!_controlContainer.gameObject.activeSelf) OpenControl();
                else Close();
            }
        }

        public void OpenFull()
        {
            _viewerContainer.gameObject.SetActive(true);
            _controlContainer.gameObject.SetActive(true);

            _viewerContainer.DOAnchorPosX(0, .25f);
            _controlContainer.DOAnchorPosX(0, .25f);
        }

        public void OpenControl()
        {
            _controlContainer.gameObject.SetActive(true);
            
            _controlContainer.DOAnchorPosX(0, .25f);
            
            CloseViewer();
        }

        public void Close()
        {
            CloseViewer();
            CloseControl();
        }

        public void CloseViewer()
        {
            var tween =
                _viewerContainer.DOAnchorPosX(DisabledPosition, .25f);
            
            tween.onComplete += () => _viewerContainer.gameObject.SetActive(false);
        }

        public void CloseControl()
        {
            var tween = 
                _controlContainer.DOAnchorPosX(DisabledPosition, .25f);
            
            tween.onComplete += () => _controlContainer.gameObject.SetActive(false);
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
            foreach (var button in _content.GetComponentsInChildren<Button>())
            {
                Destroy(button.gameObject);
            }
        }
    }
}