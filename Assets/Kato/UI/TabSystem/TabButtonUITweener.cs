using Kato.UI.Animations;
using UnityEngine;

namespace Kato.UI.TabSystem
{
    [AddComponentMenu("Kato/UI/Tab System/TabButton Tweener", 38)]
    [RequireComponent(typeof(TabButton))]
    public class TabButtonUITweener : UITweener
    {
        private TabButton _tabButton;

        private void Awake()
        {
            _tabButton = GetComponent<TabButton>();

            SubscribeToButtonEvents();
        }

        private void SubscribeToButtonEvents()
        {
            _tabButton.TabEvents.selectionEvents.OnTabSelected.AddListener(() => RunAnimation("Selected"));
            _tabButton.TabEvents.selectionEvents.OnTabDeselected.AddListener(() => RollbackAnimation("Selected"));
            
            _tabButton.TabEvents.highlightEvents.OnHighlighted.AddListener(() => RunAnimation("Highlighted"));
            _tabButton.TabEvents.highlightEvents.OnHighlightCanceled.AddListener(() => RollbackAnimation("Highlighted"));
        }
    }
}