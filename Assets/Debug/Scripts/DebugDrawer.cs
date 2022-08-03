using DG.Tweening;
using LunacyDebug.Debug.Scripts.Components.Drawers.Base;
using Redcode.Extensions;
using UnityEngine;
using UnityEngine.InputSystem;

namespace LunacyDebug.Debug.Scripts
{
    [RequireComponent(typeof(RectTransform))]
    public abstract class DebugDrawer : MonoBehaviour
    {
        [field: SerializeField] public string Name { get; private set; }
        
        protected RectTransform Container;
        protected DebugDrawerViewer DebugDrawerViewer;

        private readonly InputAction _closeInput = new();
        private float _disabledPosition;
        
        private void Awake()
        {
            DebugDrawerViewer = GetComponentInParent<DebugDrawerViewer>();
            
            Container = GetComponentInChildren<DDrwMarkerContainer>(true).GetComponent<RectTransform>();
            
            ResetContainer();
        }
        
        private void Start()
        {
            BindEscapeInput();
            Init();
        }
        
        public void Toggle()
        {
            if (!Container.gameObject.activeSelf) Open();
            else  DebugDrawerViewer.CloseAll();
        }

        public void Open()
        {
            Container.gameObject.SetActive(true);
            var tween = Container.DOAnchorPosX(0, .25f);
            
            OnOpen();
            
            tween.onComplete += AfterOpen;

            DebugDrawerViewer.ActiveDrawer = this;
            DebugDrawerViewer.CloseAllWithoutActive();
        }

        public void Close()
        {
            if (!Container.gameObject.activeSelf) return;

            var tween = Container.DOAnchorPosX(_disabledPosition, .25f);

            OnClose();

            tween.onComplete += AfterClose;
            tween.onComplete += () => Container.gameObject.SetActive(false);
        }

        private void ResetContainer()
        {
            _disabledPosition = GetComponent<RectTransform>().rect.width;

            Container.gameObject.SetActive(false);
            Container.anchoredPosition = Container.anchoredPosition.WithX(_disabledPosition);
        }

        private void BindEscapeInput()
        {
            _closeInput.AddBinding("<Keyboard>/escape");
            _closeInput.Enable();
            _closeInput.started += delegate { DebugDrawerViewer.CloseAll(); };
        }
        
        public virtual void OnOpen() { }
        public virtual void OnClose() { }
        public virtual void AfterOpen() { }
        public virtual void AfterClose() { }

        public abstract void Init();
    }
}