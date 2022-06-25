using System;
using DG.Tweening;
using UnityEngine;

namespace Plugins.RuntimeInspector.Scripts
{
    public sealed class HierarchyAndInspectorViewer : MonoBehaviour
    {
        [SerializeField] private RectTransform _hierarchy;
        [SerializeField] private RectTransform _inspector;

        private Vector2 _enabledPositions;
        private Vector2 _disabledPositions;

        private void Awake()
        {
            Init();
            Reset();
        }
        
        public void Toggle()
        {
            if (_hierarchy.gameObject.activeSelf || _inspector.gameObject.activeSelf) Close();
            else Open();
        }

        public void Open()
        {
            _hierarchy.gameObject.SetActive(true);
            _inspector.gameObject.SetActive(true);
            
            _hierarchy.DOAnchorPosX(_enabledPositions.x, 0.25f);
            _inspector.DOAnchorPosX(_enabledPositions.y, 0.25f);
        }

        public void Close()
        {
            var tweenHierarchy = _hierarchy.DOAnchorPosX(_disabledPositions.x, 0.25f);
            var tweenInspector = _inspector.DOAnchorPosX(_disabledPositions.y, 0.25f);

            tweenHierarchy.onComplete += () => _hierarchy.gameObject.SetActive(false);
            tweenInspector.onComplete += () => _inspector.gameObject.SetActive(false);
        }

        private void Init()
        {
            _enabledPositions = new Vector2(_hierarchy.anchoredPosition.x, _inspector.anchoredPosition.x);

            if (Math.Abs(_hierarchy.rect.width - _inspector.rect.width) > 1f) return;

            _disabledPositions = 
                new Vector2(_enabledPositions.x + _hierarchy.rect.width, _enabledPositions.y - _inspector.rect.width);
        }

        private void Reset()
        {
            _hierarchy.anchoredPosition = new Vector2(_disabledPositions.x, _hierarchy.anchoredPosition.y);
            _inspector.anchoredPosition = new Vector2(_disabledPositions.y, _inspector.anchoredPosition.y);
            
            _hierarchy.gameObject.SetActive(false);
            _inspector.gameObject.SetActive(false);
        }
    }
}
