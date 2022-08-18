using System;
using System.Linq;
using Lunacy.Runtime.Core.Services.Settings;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace LunacyDebug.Components.Windows
{
    public sealed class DWindowResolution : DebugWindow
    {
        [FoldoutGroup("Components")] [SerializeField] private RectTransform _resolutionsContent;
        [FoldoutGroup("Components")] [SerializeField] private RectTransform _displayModesContent;
        [FoldoutGroup("Components")] [SerializeField] private TextMeshProUGUI _infoText;
        [FoldoutGroup("Components")] [SerializeField] private Button _buttonPrefab;
        
        private GameSettings _gameSettings;
        
        [Inject]
        public void Construct(GameSettings gameSettings)
        {
            _gameSettings = gameSettings;
        }
        
        protected override void Init()
        {
            ManualResolutionButtonsUpdate();
            ManualDisplayModeButtonsUpdate();
        }
        
        public void ManualResolutionButtonsUpdate()
        {
            DestroyResolutionButtons();
            InstantiateResolutionButtons();
        }
        
        public void ManualDisplayModeButtonsUpdate()
        {
            DestroyDisplayModeButtons();
            InstantiateDisplayModeButtons();
        }
        
        private void UpdateResolutionInfo()
        {
            _infoText.SetText(
                "RESOLUTION " + 
                $"<color=orange>{Screen.currentResolution.width.ToString()}x{Screen.currentResolution.height.ToString()}</color>");
        }
        
        private void InstantiateResolutionButtons()
        {
            foreach (var resolution in Screen.resolutions.Where(res => res.refreshRate == 60).Reverse())
            {
                var resolutionButton = Instantiate(_buttonPrefab, _resolutionsContent);
                resolutionButton.gameObject.SetActive(true);
                
                var tmp = resolutionButton.GetComponentInChildren<TextMeshProUGUI>();
                tmp.color = Color.white;
                tmp.SetText($"{resolution.width.ToString()}x{resolution.height.ToString()}");
                
                resolutionButton.onClick.AddListener(() =>
                {
                    if (Screen.currentResolution.width == resolution.width && Screen.currentResolution.height == resolution.height) return;
                    
                    _gameSettings.Video.Resolution.Value = new Vector2Int(resolution.width, resolution.height);
                    UpdateResolutionInfo();
                });
            }
        }
        
        private void InstantiateDisplayModeButtons()
        {
            foreach (var screenMode in Enum.GetValues(typeof(FullScreenMode)))
            {
                var screenModeButton = Instantiate(_buttonPrefab, _displayModesContent);
                screenModeButton.gameObject.SetActive(true);
                
                var tmp = screenModeButton.GetComponentInChildren<TextMeshProUGUI>();
                tmp.color = Color.white;
                tmp.SetText($"{Enum.GetName(typeof(FullScreenMode), screenMode)}");
                
                screenModeButton.onClick.AddListener(() =>
                {
                    if (Enum.GetName(typeof(FullScreenMode), screenMode) == Screen.fullScreenMode.ToString()) return;
                    
                    _gameSettings.Video.DisplayMode.Value = (FullScreenMode) screenMode;
                });
            }
        }
        
        private void DestroyResolutionButtons()
        {
            var buttons = _resolutionsContent.GetComponentsInChildren<Button>();

            if (buttons == null) return;

            foreach (var button in buttons)
            {
                Destroy(button.gameObject);
            }
        }
        
        private void DestroyDisplayModeButtons()
        {
            var buttons = _displayModesContent.GetComponentsInChildren<Button>();

            if (buttons == null) return;

            foreach (var button in buttons)
            {
                Destroy(button.gameObject);
            }
        }
    }
}