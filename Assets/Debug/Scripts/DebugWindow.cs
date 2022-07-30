using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LunacyDebug.Debug.Scripts
{
    [RequireComponent(typeof(RectTransform))]
    public abstract class DebugWindow : MonoBehaviour, IPointerDownHandler
    {
        [field: SerializeField] public string Name { get; private set; }
        
        [FoldoutGroup("General")]
        [SerializeField] private Graphic _focusGraphic;

        [FoldoutGroup("General")]
        [SerializeField] protected RectTransform Container;

        private void Start()
        {
            Init();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (eventData.pointerCurrentRaycast.gameObject == _focusGraphic.gameObject)
            {
                Focus();
            }
        }

        public void Open()
        {
            Container.gameObject.SetActive(true);
        }

        public void Close()
        {
            Container.gameObject.SetActive(false);
        }

        public void Toggle()
        {
            Container.gameObject.SetActive(!Container.gameObject.activeSelf);
        }

        protected virtual void Focus()
        {
            transform.SetAsLastSibling();
        }

        protected abstract void Init();
    }
}