using System.Collections.Generic;
using UnityEngine;

namespace Debug.Scripts
{
    public sealed class DebugWindowViewer : MonoBehaviour
    {
        public List<DebugWindow> Windows { get; } = new();

        private void Start()
        {
            foreach (var window in GetComponentsInChildren<DebugWindow>())
            {
                Windows.Add(window);
            }
        }

        public void CloseAllWindows()
        {
            foreach (var window in Windows)
            {
                window.Close();
            }
        }
    }
}