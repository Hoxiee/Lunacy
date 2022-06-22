using DG.Tweening;
using Redcode.Extensions;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Debug.Scripts
{
    [RequireComponent(typeof(RectTransform))]
    public abstract class DebugDrawer : MonoBehaviour
    {
        [field: SerializeField] public string Name { get; private set; }
        
        [FoldoutGroup("General"), PropertySpace(SpaceAfter = 8)]
        [SerializeField] protected InputAction ToggleInput = new();
        
        [FoldoutGroup("General")]
        [SerializeField] protected RectTransform Container;
        
        private readonly InputAction _closeInput = new();

        private DebugDrawerViewer _debugDrawerViewer;

        private float _disabledPosition;
        
        public void AddDrawerViewer(DebugDrawerViewer debugDrawerViewer)
        {
            _debugDrawerViewer = debugDrawerViewer;
        }

        private void Awake()
        {
            ResetContainer();
            
            BindToggleInput();
            BindEscapeInput();
            
            Init();
        }

        public void Toggle()
        {
            if (!Container.gameObject.activeSelf) Open();
            else  _debugDrawerViewer.CloseAllDrawers();
        }

        public void Open()
        {
            Container.gameObject.SetActive(true);
            var tween = Container.DOAnchorPosX(0, .25f);
            
            OnOpen();
            
            tween.onComplete += AfterOpen;

            _debugDrawerViewer.ActiveDrawer = this;
            _debugDrawerViewer.CloseAllDrawers(true);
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

        private void BindToggleInput()
        {
            ToggleInput.Enable();
            ToggleInput.performed += delegate { Toggle(); };
        }

        private void BindEscapeInput()
        {
            _closeInput.AddBinding("<Keyboard>/escape");
            _closeInput.Enable();
            _closeInput.started += delegate { _debugDrawerViewer.CloseAllDrawers(); };
        }
        
        public virtual void OnOpen() { }
        public virtual void OnClose() { }
        public virtual void AfterOpen() { }
        public virtual void AfterClose() { }
        
        public abstract void Init();
    }
}