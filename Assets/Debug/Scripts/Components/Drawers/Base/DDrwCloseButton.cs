using UnityEngine;
using UnityEngine.EventSystems;

namespace LunacyDebug.Debug.Scripts.Components.Drawers.Base
{
    public sealed class DDrwCloseButton : MonoBehaviour, IPointerDownHandler
    {
        public void OnPointerDown(PointerEventData eventData)
        {
            GetComponentInParent<DebugDrawer>().Close();
        }
    }
}