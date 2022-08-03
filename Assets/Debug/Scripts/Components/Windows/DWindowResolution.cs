using System.Linq;
using Lunacy.Core;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace LunacyDebug.Debug.Scripts.Components.Windows
{
    public sealed class DWindowResolution : DebugWindow
    {
        [FoldoutGroup("Components")] [SerializeField] private RectTransform _content;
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
            ManualButtonsUpdate();
        }
        
        public void ManualButtonsUpdate()
        {
            DestroyButtons();
            InstantiateButtons();
        }
        
        private void UpdateResolutionInfo()
        {
            _infoText.SetText(
                "Current: " + 
                $"<color=orange><b>{Screen.currentResolution.width}x{Screen.currentResolution.height}</b></color>");
        }
        
        private void InstantiateButtons()
        {
            foreach (var resolution in Screen.resolutions.Where(res => res.refreshRate == 60).Reverse())
            {
                var resolutionButton = Instantiate(_buttonPrefab, _content);
                resolutionButton.gameObject.SetActive(true);
                
                var tmp = resolutionButton.GetComponentInChildren<TextMeshProUGUI>();
                tmp.color = Color.white;
                tmp.SetText($"{resolution.width.ToString()}x{resolution.height.ToString()}");
                
                resolutionButton.onClick.AddListener(() =>
                {
                    if (Screen.currentResolution.width == resolution.width && Screen.currentResolution.height == resolution.height) return;
                    
                    _gameSettings.SetResolution((uint) resolution.width, (uint) resolution.height);
                    UpdateResolutionInfo();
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