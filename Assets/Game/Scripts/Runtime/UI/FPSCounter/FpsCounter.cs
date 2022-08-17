using Lunacy.Runtime.Core.Services.Settings;
using TMPro;
using UnityEngine;
using Zenject;

namespace Lunacy.Runtime.UI.FPSCounter
{
    public sealed class FpsCounter : MonoBehaviour
    {
        [SerializeField] private RectTransform _container;
        [Space]
        [SerializeField] private TextMeshProUGUI _counterText;
        [SerializeField] private float _refreshRate = 1f;

        private GameSettings _gameSettings;
        
        [Inject]
        public void Construct(GameSettings settings)
        {
            _gameSettings = settings;
        }

        private void Awake()
        {
            ToggleCounter(_gameSettings.Game.FpsCounter.Value);
        }

        private void OnEnable()
        {
            _gameSettings.Game.FpsCounter.OnValueChanged += ToggleCounter;
        }
        
        private void OnDisable()
        {
            _gameSettings.Game.FpsCounter.OnValueChanged -= ToggleCounter;
        }
        
        private void ToggleCounter(bool active)
        {
            _container.gameObject.SetActive(active);

            if (_container.gameObject.activeSelf)
            {
                InvokeRepeating(nameof(UpdateFPSCounter), 1, _refreshRate);
            }
            else
            {
                CancelInvoke();
            }
        }
        
        private void UpdateFPSCounter()
        {
            var fps = (int)(1f / Time.unscaledDeltaTime);
            var color = fps < 29 ? fps < 14 ? "red" : "orange" : "green";
            
            _counterText.SetText($"<color={color}>{fps.ToString()}</color> FPS");
        }
    }
}