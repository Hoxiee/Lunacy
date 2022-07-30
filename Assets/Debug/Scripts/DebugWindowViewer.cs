using System.Collections.Generic;
using UnityEngine;

namespace LunacyDebug.Debug.Scripts
{
    public sealed class DebugWindowViewer : MonoBehaviour
    {
        [field: SerializeField] public List<DebugWindow> Windows { get; private set; }
        
        public void AddWindow(DebugWindow window)
        {
            Windows.Add(window);
        }

        public void RemoveWindow(DebugWindow window)
        {
            window.Close();
            Windows.Remove(window);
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