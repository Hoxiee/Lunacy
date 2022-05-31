using Game.Scripts.Core;
using TMPro;
using UnityEngine;

namespace Game.Scripts.UI.FPSCounter
{
    public class FpsCounter : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI counterText;
        [SerializeField] private float refreshRate = 1f;
        
        private void Start()
        {
            OnCounterUpdated(GameSettings.FPSCounter);

            GameSettings.FPSCounterUpdated += OnCounterUpdated;
        }

        private void OnDestroy()
        {
            GameSettings.FPSCounterUpdated -= OnCounterUpdated;
        }

        private void OnCounterUpdated(bool active)
        {
            gameObject.SetActive(active);

            if (gameObject.activeSelf)
            {
                InvokeRepeating(nameof(VisualizeFPS), 1, refreshRate);
            }
            else
            {
                CancelInvoke();
            }
        }

        private void VisualizeFPS()
        {
            var fps = (int)(1f / Time.unscaledDeltaTime);
            var fpsColor = fps < 29 ? fps < 14 ? "red" : "orange" : "green";
            counterText.SetText($"<color={fpsColor}>{fps}</color> FPS");
        }
    }
}