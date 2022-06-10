using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Debug.Scripts
{
    [RequireComponent(typeof(RectTransform))]
    public class DebugWindow : MonoBehaviour, IPointerDownHandler
    {
        [field: SerializeField] public string Name { get; private set; }
        
        [Space] [SerializeField] private Graphic focusGraphic;

        public void OnPointerDown(PointerEventData eventData)
        {
            if (eventData.pointerCurrentRaycast.gameObject == focusGraphic.gameObject)
            {
                Focus();
            }
        }

        public void Open()
        {
            gameObject.SetActive(true);
        }

        public void Close()
        {
            gameObject.SetActive(false);
        }

        public void Toggle()
        {
            gameObject.SetActive(!gameObject.activeSelf);
        }

        private void Focus()
        {
            transform.SetAsLastSibling();
        }
    }
}