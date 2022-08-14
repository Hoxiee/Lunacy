using UnityEngine;
using UnityEngine.EventSystems;

namespace LunacyDebug.Components.Drawers.Base
{
    public sealed class DDrwCloseButton : MonoBehaviour, IPointerDownHandler
    {
        public void OnPointerDown(PointerEventData eventData)
        {
            GetComponentInParent<DebugDrawer>().Close();
        }
    }
}