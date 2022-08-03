using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LunacyDebug.Debug.Scripts.Components.Windows.Base
{
    [RequireComponent(typeof(Image))]
    public sealed class DWinFocusTarget : MonoBehaviour, IPointerDownHandler
    {
        private DebugWindow _debugWindow;
        
        private void Awake()
        {
            _debugWindow = GetComponentInParent<DebugWindow>();
        }
        
        public void OnPointerDown(PointerEventData eventData)
        {
            Focus();
        }
        
        private void Focus()
        {
            _debugWindow.transform.SetAsLastSibling();
        }
    }
}