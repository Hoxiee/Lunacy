using SRDebugger;
using UnityEngine;

namespace Debug.Scripts.SROptions
{
    // ReSharper disable once InconsistentNaming
    public sealed class SRDebugWindowsOptionsInstaller : MonoBehaviour
    {
        private void Start()
        {
            var windows = GetComponentsInChildren<DebugWindow>(true);

            if (windows.Length == 0) return;

            foreach (var window in windows)
            {
                if (string.IsNullOrEmpty(window.Name)) continue;
                
                SRDebug.Instance.AddOption(OptionDefinition.FromMethod(window.Name, window.Toggle));
            }
        }
    }
}