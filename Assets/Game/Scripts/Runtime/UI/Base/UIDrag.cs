using UnityEngine;
using UnityEngine.EventSystems;

namespace Game.Scripts.Runtime.UI.Base
{
    [RequireComponent(typeof(RectTransform))]
    public sealed class UIDrag : MonoBehaviour, IBeginDragHandler, IDragHandler
    {
        [SerializeField] private RectTransform _container;

        private Vector2 _beginDragPosition;
        
        public void OnBeginDrag(PointerEventData eventData)
        {
            _beginDragPosition = _container.anchoredPosition - eventData.pointerCurrentRaycast.screenPosition;
        }

        public void OnDrag(PointerEventData eventData)
        {
            var position = eventData.pointerCurrentRaycast.screenPosition;
            
            if (position.x >= Screen.width || position.x <= 0f || position.y >= Screen.height || position.y <= 0f)
                return;
            
            _container.anchoredPosition = position + _beginDragPosition;
        }
    }
}