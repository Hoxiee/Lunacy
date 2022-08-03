using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using UnityEngine;

namespace LunacyDebug.Debug.Scripts
{
    public sealed class DebugWindowViewer : MonoBehaviour
    {
        [SerializeField] private bool _fetchOnStart;
        
        [field: ShowInInspector, ReadOnly] public List<DebugWindow> Windows { get; private set; }
        
        private void Start()
        {
            if (_fetchOnStart) Windows = GetComponentsInChildren<DebugWindow>().ToList();
        }
        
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
        
#if UNITY_EDITOR
        [Button(ButtonSizes.Large, Name = "Fetch Windows")]
        private void Button_FetchWindows()
        {
            Windows = GetComponentsInChildren<DebugWindow>().ToList();
        }
#endif
    }
}