using LunacyDebug.Debug.Scripts.Components.Windows.Base;
using UnityEngine;

namespace LunacyDebug.Debug.Scripts
{
    [RequireComponent(typeof(RectTransform))]
    public abstract class DebugWindow : MonoBehaviour
    {
        [field: SerializeField] public string Name { get; private set; }
        
        protected RectTransform Container;
        
        private void Awake()
        {
            Container = GetComponentInChildren<DWinMarkerContainer>(true).GetComponent<RectTransform>();
        }

        private void Start()
        {
            Init();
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

        protected abstract void Init();
    }
}