using System.Collections.Generic;
using UnityEngine;

namespace Debug.Scripts
{
    public sealed class DebugWindowViewer : MonoBehaviour
    {
        public List<DebugWindow> Windows { get; } = new();

        private void Awake()
        {
            var windows = GetComponentsInChildren<DebugWindow>();

            if (windows == null) return;
            
            foreach (var window in windows)
            {
                Windows.Add(window);
            }
        }

        public void CloseAll()
        {
            foreach (var window in Windows)
            {
                window.Close();
            }
        }
    }
}