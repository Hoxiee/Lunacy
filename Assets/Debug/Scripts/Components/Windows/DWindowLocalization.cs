using System.Text;
using Kato.Localization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Debug.Scripts.Components.Windows
{
    [DisallowMultipleComponent]
    public sealed class DWindowLocalization : DebugWindow
    {
        [Header("Components")]
        [SerializeField] private RectTransform _content;
        [SerializeField] private TextMeshProUGUI _infoText;
        [Space]
        [SerializeField] private Button _buttonPrefab;

        private GameLocalization _localization;
        
        public override void Init()
        {
            InstantiateButtons();
        }
        
        [Inject]
        public void Construct(GameLocalization localization)
        {
            _localization = localization;
        }

        private void OnEnable()
        {
            UpdateLanguagesInfo();
        }

        private void UpdateLanguagesInfo()
        {
            var info = new StringBuilder();

            info.AppendLine($"<size=16.5>current: <color=yellow>{_localization.CurrentLanguage.Code}</color></size>");
            info.AppendLine();

            foreach (var language in _localization.Languages)
            {
                info.AppendLine($"{language.Code}: <color=orange>{language.Keys.Count}</color>");
            }

            _infoText.SetText(info);
        }

        private void InstantiateButtons()
        {
            foreach (var language in _localization.Languages)
            {
                var langButton = Instantiate(_buttonPrefab, _content);
                langButton.gameObject.SetActive(true);
                
                var tmp = langButton.GetComponentInChildren<TextMeshProUGUI>();
                tmp.color = Color.white;
                tmp.SetText($"{language.Code} ({language.Name})");

                langButton.onClick.AddListener(() =>
                {
                    if (_localization.CurrentLanguage.Code == language.Code) return;

                    _localization.UpdateLanguage(language.Code);
                    UpdateLanguagesInfo();
                });
            }
        }
    }
}