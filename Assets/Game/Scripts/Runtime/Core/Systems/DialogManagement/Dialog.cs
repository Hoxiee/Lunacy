using System;
using System.Collections.Generic;
using Kato.AdvancedProceduralUI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Lunacy.Runtime.Core.Systems.DialogManagement
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(RectTransform))]
    public sealed class Dialog : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private TextMeshProUGUI _headerText;
        [SerializeField] private TextMeshProUGUI _messageText;
        [SerializeField] private Image _separator;
        [Space]
        [SerializeField] private RectTransform _buttonTemplate;
        [SerializeField] private RectTransform _buttonContainer;

        private RectTransform _rectTransform;

        private void Awake()
        {
            _rectTransform = GetComponent<RectTransform>();
        }

        public void Init(DialogData data)
        {
            if (data.DialogSize != Vector2.zero)
            {
                _rectTransform.sizeDelta = data.DialogSize;
            }
            
            _headerText.SetText(data.Header);
            _messageText.SetText(data.Message);
            _separator.gameObject.SetActive(!string.IsNullOrEmpty(_headerText.text) && data.ShowSeparator);

            foreach (var buttonData in data.Buttons)
            {
                var buttonObj = Instantiate(_buttonTemplate, _buttonContainer);
                
                buttonObj.gameObject.SetActive(true);
                
                var button = buttonObj.GetComponentInChildren<Button>();
                var buttonText = buttonObj.GetComponent<TextMeshProUGUI>();
                var buttonBackground = buttonObj.GetComponentInChildren<APImage>();
                
                buttonText.SetText(buttonData.Text);
                buttonText.color = buttonData.Color;
                buttonBackground.color = buttonData.Color;
                
                button.onClick.AddListener(buttonData.Callback.Invoke);
            }

            LayoutRebuilder.ForceRebuildLayoutImmediate(_buttonContainer);
        }

        public struct DialogData
        {
            public string Header;
            public string Message;
            public Vector2 DialogSize;
            public bool ShowSeparator;
            public List<DialogButton> Buttons;
            
            public void AddButton(string text, Color color, Action callback)
            {
                Buttons ??= new List<DialogButton>();
                
                if (Buttons.Count > 4) return;
                
                Buttons.Add(new DialogButton(text, color, callback));
            }
        
            public readonly struct DialogButton
            {
                public string Text { get; }
                public Color Color { get; }
                public Action Callback { get; }
        
                public DialogButton(string text, Color color, Action callback)
                {
                    Text = text;
                    Color = color;
                    Callback = callback;
                }
            }
        }
    }
}