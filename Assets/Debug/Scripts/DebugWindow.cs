using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Debug.Scripts
{
    [RequireComponent(typeof(RectTransform))]
    public abstract class DebugWindow : MonoBehaviour, IPointerDownHandler
    {
        [field: SerializeField] public string Name { get; private set; }
        
        [FoldoutGroup("General")]
        [SerializeField] private Graphic _focusGraphic;

        public void OnPointerDown(PointerEventData eventData)
        {
            if (eventData.pointerCurrentRaycast.gameObject == _focusGraphic.gameObject)
            {
                transform.SetAsLastSibling();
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

        public abstract void Init();
    }
}