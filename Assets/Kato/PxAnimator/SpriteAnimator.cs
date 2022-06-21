using UnityEngine;
#if ODIN_INSPECTOR
using Sirenix.OdinInspector;
#endif

namespace Kato.PxAnimator
{
    [RequireComponent(typeof(SpriteRenderer))]
    [AddComponentMenu("Kato/Game/Animator/Px Sprite Animator", 36)]
    public sealed class SpriteAnimator : PxAnimator
    {
        private SpriteRenderer _spriteRenderer;
        private Vector3 _position;

        protected override void Awake()
        {
            base.Awake();
            
            _spriteRenderer = GetComponent<SpriteRenderer>();
            _position = _spriteRenderer.transform.localPosition;
        }

        protected override void RenderFrame(Sprite frame, Vector2 offset, Vector2 size)
        {
            _spriteRenderer.sprite = frame;
            _spriteRenderer.transform.localPosition = new Vector3(_position.x + offset.x, _position.y + offset.y);
            if (size != Vector2.zero) _spriteRenderer.transform.localScale = new Vector3(size.x, size.y, 1);;
        }

#if UNITY_EDITOR && ODIN_INSPECTOR
        [FoldoutGroup("DEBUG")]
        [Button("Start animation", ButtonStyle.FoldoutButton), DisableInEditorMode]
        private void DebugStartAnimation(string animationName, bool startRepeated)
        {
            if (string.IsNullOrEmpty(animationName)) return;
            
            Debug.Log($"[DEBUG] Starting \"{animationName}\" animation");
            _spriteRenderer ??= GetComponent<SpriteRenderer>();
            StartAnimation(animationName, startRepeated);
        }

        [FoldoutGroup("DEBUG")]
        [Button("Stop animation"), DisableInEditorMode]
        private void DebugStopAnimation()
        {
            Debug.Log($"[DEBUG] Stopping current animation");
            ResetAnimation();
            CancelInvoke();
        }

        [FoldoutGroup("DEBUG")]
        [Button("Continue animation"), DisableInEditorMode]
        private void DebugContinueAnimation()
        {
            Debug.Log($"[DEBUG] Current animation continued");
            ContinueAnimation();
        }

        [FoldoutGroup("DEBUG")]
        [Button("Pause animation"), DisableInEditorMode]
        private void DebugPauseAnimation()
        {
            Debug.Log($"[DEBUG] Current animation paused");
            PauseAnimation();
        }
#endif
    }
}