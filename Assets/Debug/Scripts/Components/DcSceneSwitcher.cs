using System.IO;
using DG.Tweening;
using Redcode.Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Debug.Scripts.Components
{
    [DisallowMultipleComponent]
    public class DcSceneSwitcher : MonoBehaviour
    {
        [Header("General")]
        [SerializeField] private InputAction _toggleContainer = new();
        [Space] [SerializeField] private RectTransform _container;

        [Header("Components")]
        [SerializeField] private RectTransform _content;
        [SerializeField] private Button _buttonPrefab;

        [Header("Additional")]
        [SerializeField] private DcMenuViewer _menuViewerContent;
        
        private readonly InputAction _inputEscape = new();

        private const float DisabledPosition = 384;

        private void Awake()
        {
            ManualButtonsUpdate();

            _container.gameObject.SetActive(false);

            _container.anchoredPosition = _container.anchoredPosition.WithX(DisabledPosition);

            _inputEscape.AddBinding("<Keyboard>/escape");

            _inputEscape.Enable();
            _toggleContainer.Enable();

            _inputEscape.started += delegate { Close(); };
            _toggleContainer.performed += delegate { Toggle(); };
        }

        public void Toggle()
        {
            if (_container.gameObject.activeSelf) Close();
            else Open();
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
            InstantiateButtons();
        }

        private void CloseAnotherUIs()
        {
            if (_menuViewerContent.gameObject.activeSelf) _menuViewerContent.Close();
        }
        
        private void InstantiateButtons()
        {
            for (var i = 0; i < SceneManager.sceneCount; i++)
            {
                var sceneButton = Instantiate(_buttonPrefab, _content.transform);
                sceneButton.gameObject.SetActive(true);

                var sceneName = Path.GetFileNameWithoutExtension(SceneUtility.GetScenePathByBuildIndex(i));

                sceneButton.GetComponentInChildren<TextMeshProUGUI>().SetText(sceneName);

                sceneButton.onClick.AddListener(() =>
                {
                    if (SceneManager.GetActiveScene().name != sceneName)
                    {
                        SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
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