using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace Kato.UI.TabSystem
{
    [DisallowMultipleComponent]
    [AddComponentMenu("Kato/UI/Tab System/Tab Button", 38)]
    public class TabButton : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler, IPointerExitHandler
    {
        [Header("General")]
        [SerializeField] private bool interactable = true;
        [SerializeField] private TabGroup tabGroup;
        [Space]
        [SerializeField] private Events events;

        public bool Interactable => interactable;
        public Events TabEvents => events;

        private void Start()
        {
            tabGroup ??= GetComponentInParent<TabGroup>();
            
            tabGroup.Subscribe(this);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (interactable == false || tabGroup.SelectedTab == this) return;
            
            events.highlightEvents.OnHighlighted?.Invoke();
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (interactable == false) return;
            
            tabGroup.SelectTab(this);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (interactable == false || tabGroup.SelectedTab == this) return;
            
            events.highlightEvents.OnHighlightCanceled?.Invoke();
        }

        public void Select()
        {
            events.selectionEvents.OnTabSelected?.Invoke();
        }

        public void Deselect()
        {
            events.selectionEvents.OnTabDeselected?.Invoke();
        }

        [Serializable]
        public struct Events
        {
            // [Header("Selection events")]
            // public UnityEvent OnTabSelected;
            // public UnityEvent OnTabDeselected;
            //
            // [Header("Highlight events")]
            // public UnityEvent OnHighlighted;
            // public UnityEvent OnHighlightCanceled;

            public SelectionEvents selectionEvents;
            public HighlightEvents highlightEvents;
            
            [Serializable]
            public struct SelectionEvents
            {
                public UnityEvent OnTabSelected;
                public UnityEvent OnTabDeselected;
            }
            
            [Serializable]
            public struct HighlightEvents
            {
                public UnityEvent OnHighlighted;
                public UnityEvent OnHighlightCanceled;
            }
        }
    }
}