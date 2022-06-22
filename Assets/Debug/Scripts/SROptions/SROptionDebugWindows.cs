using Debug.Scripts.SROptions.Base;
using UnityEngine;

namespace Debug.Scripts.SROptions
{
    // ReSharper disable once InconsistentNaming
    public sealed class SROptionDebugWindows : SROption
    {
        public SROptionDebugWindows(RectTransform container)
        {
            InstallDebugWindows(container);
        }

        private void InstallDebugWindows(RectTransform container)
        {
            var windows = container.GetComponentsInChildren<DebugWindow>(true);

            if (windows.Length == 0) return;

            foreach (var window in windows)
            {
                if (string.IsNullOrEmpty(window.Name)) continue;

                AddMethodOption(window.Name, window.Toggle, "Debug Windows");
            }
        }
    }
}