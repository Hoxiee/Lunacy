using Lunacy.Core;
using TMPro;
using UnityEngine;
using Zenject;

namespace Lunacy.UI.FPSCounter
{
    public sealed class FpsCounter : MonoBehaviour
    {
        [SerializeField] private RectTransform _container;
        [Space]
        [SerializeField] private TextMeshProUGUI _counterText;
        [SerializeField] private float _refreshRate = 1f;

        private GameSettings _gameSettings;

        [Inject]
        public void Construct(GameSettings gameSettings)
        {
            _gameSettings = gameSettings;
        }

        private void Start()
        {
            ToggleVisibility(_gameSettings.FPSCounter);

            _gameSettings.FPSCounterUpdated += ToggleVisibility;
        }

        private void OnDestroy()
        {
            _gameSettings.FPSCounterUpdated -= ToggleVisibility;
        }

        private void ToggleVisibility(bool active)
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
            var fpsColor = fps < 29 ? fps < 14 ? "red" : "orange" : "green";
            _counterText.SetText($"<color={fpsColor}>{fps}</color> FPS");
        }
    }
}