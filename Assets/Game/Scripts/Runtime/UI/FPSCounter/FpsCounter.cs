using Lunacy.Runtime.Core;
using TMPro;
using UnityEngine;

namespace Lunacy.Runtime.UI.FPSCounter
{
    public sealed class FpsCounter : MonoBehaviour
    {
        [SerializeField] private RectTransform _container;
        [Space]
        [SerializeField] private TextMeshProUGUI _counterText;
        [SerializeField] private float _refreshRate = 1f;

        private void Start()
        {
            ToggleVisibility(GameSettings.Instance.FPSCounter);

            GameSettings.Instance.FPSCounterUpdated += ToggleVisibility;
        }

        private void OnDestroy()
        {
            GameSettings.Instance.FPSCounterUpdated -= ToggleVisibility;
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