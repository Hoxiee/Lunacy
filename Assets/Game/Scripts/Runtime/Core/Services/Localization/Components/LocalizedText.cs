using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Game.Scripts.Runtime.Core.Services.Localization.Components
{
    [DisallowMultipleComponent]
    [AddComponentMenu("Kato/Game/Localization/Components/Localized Text", 36)]
    public sealed class LocalizedText : MonoBehaviour
    {
        [SerializeField] private string key;
        [Space]
        [SerializeField] private TextType textType;

        private GameLocalization _localization;
        
        [Inject]
        public void Construct(GameLocalization localization)
        {
            _localization = localization;
        }
        
        private void Start()
        {
            Localize();

            _localization.LanguageUpdated += Localize;
        }

        private void OnDestroy()
        {
            _localization.LanguageUpdated -= Localize;
        }

        internal void ChangeKey(string newKey)
        {
            key = newKey;
            
            Localize();
        }
        
        private void Localize()
        {
            var value = _localization.GetStringByKey(key);
            
            if (string.IsNullOrEmpty(value) == false)
            {
                value = textType switch
                {
                    TextType.Lower => value.ToLowerInvariant(),
                    TextType.Upper => value.ToUpperInvariant(),
                    TextType.Normal => value,
                    _ => value
                };
                
                if (TryGetComponent<Text>(out var text))
                {
                    text.text = value;
                } 
                else if (TryGetComponent<TextMeshProUGUI>(out var textTMP))
                {
                    textTMP.SetText(value);
                }
                else
                {
                    Destroy(this);
                }
            }
        }

        private enum TextType
        {
            Normal,
            Lower,
            Upper
        }
    }
}