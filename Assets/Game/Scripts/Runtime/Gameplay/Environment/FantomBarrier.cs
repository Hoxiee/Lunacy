using DG.Tweening;
using UnityEngine;

namespace Game.Scripts.Runtime.Gameplay.Environment
{
    [RequireComponent(typeof(Collider2D), typeof(Rigidbody2D), typeof(SpriteRenderer))]
    public sealed class FantomBarrier : MonoBehaviour
    {
        [SerializeField] private bool _fadeAfterDeactivating = true;
        
        private SpriteRenderer _spriteRenderer;
        private Rigidbody2D _rigidbody;
        private Collider2D _collider;

        private Color _cachedSpriteColor;

        private const string LayerName = "FantomBarrier";
        private const float FadeDuration = 0.125f;

        private void Awake()
        {
            gameObject.layer = LayerMask.NameToLayer(LayerName);

            _spriteRenderer = GetComponent<SpriteRenderer>();
            _rigidbody = GetComponent<Rigidbody2D>();
            _collider = GetComponent<Collider2D>();
        }

        private void Start()
        {
            _cachedSpriteColor = _spriteRenderer.color;
        }

        public void ActivateBarrier()
        {
            _rigidbody.isKinematic = true;
            
            if (_fadeAfterDeactivating)
            {
                _spriteRenderer.DOFade(_cachedSpriteColor.a, FadeDuration);
            }
        }

        public void DeactivateBarrier()
        {
            _rigidbody.isKinematic = false;
            
            if (_fadeAfterDeactivating)
            {
                _spriteRenderer.DOFade(_cachedSpriteColor.a / 2, FadeDuration);
            }
        }

        public void ActivateBarrierForTarget(Collider2D target, bool fade)
        {
            if (fade && _fadeAfterDeactivating)
            {
                _spriteRenderer.DOFade(_cachedSpriteColor.a, FadeDuration);
            }
            
            Physics2D.IgnoreCollision(target, _collider, false);
        }

        public void DeactivateBarrierForTarget(Collider2D target, bool fade)
        {
            if (fade && _fadeAfterDeactivating)
            {
                _spriteRenderer.DOFade(_cachedSpriteColor.a / 2, FadeDuration);
            }
            
            Physics2D.IgnoreCollision(target, _collider, true);
        }
    }
}