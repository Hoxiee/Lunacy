using UnityEngine;

namespace Kato.UI.Animations
{
    [AddComponentMenu("Kato/UI/Animations/UI Tweener", 38)]
    public class UITweener : MonoBehaviour
    {
        [Header("General")]
        [SerializeField] private bool skipAnimation;

        [Header("Animations")]
        [SerializeField] private UITweenerClip[] clips;

        protected UITweenerClip[] Clips => clips;

        private void Start()
        {
            foreach (var clip in clips)
            {
                clip.UpdateDefaultValues();
            }
        }

        public void SetSkipAnimation(bool skip)
        {
            skipAnimation = skip;
        }

        public void RunAnimation(string animationName)
        {
            foreach (var clip in clips)
            {
                if (clip.Name == animationName) clip.RunAnimation(skipAnimation);
            }
        }

        public void RollbackAnimation(string animationName)
        {
            foreach (var clip in clips)
            {
                if (clip.Name == animationName) clip.RunAnimation(skipAnimation, true);
            }
        }

        public void RollbackAnimations()
        {
            foreach (var clip in clips)
            {
                clip.RunAnimation(skipAnimation, true);
            }
        }
    }
}