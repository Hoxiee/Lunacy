using DG.Tweening;
using UnityEngine;

namespace Kato.ShadowTrail
{
    [AddComponentMenu("Kato/Game/Shadow Trail", 36)]
    public sealed class ShadowTrail : MonoBehaviour
    {
        [Header("General")]
        public bool Emitting;
        public bool SmoothAttenuation;

        [Header("Config")]
        [SerializeField] private Color _color = new Color32(128, 128, 128, 128);
        [SerializeField] private float _distanceBetweenShadows = 0.2f;
        [SerializeField] private float _destroyTime = 0.175f;

        [Header("Components")]
        [SerializeField] private GameObject _shadowPrefab;
        [SerializeField] private SpriteRenderer _spriteRenderer;

        private Vector2 _latestPosition = Vector2.zero;
        private GameObject _pool;

        private void Awake()
        {
            _spriteRenderer ??= GetComponent<SpriteRenderer>();
            _spriteRenderer ??= GetComponentInChildren<SpriteRenderer>();

            if (_spriteRenderer == null)
            {
                throw new UnityException("ShadowTrail couldn't work without SpriteRenderer");
            }

            _pool = new GameObject("Shadow Pool");
        }

        private void LateUpdate()
        {
            SpawnShadowIfNeeded();
        }

        private void SpawnShadowIfNeeded()
        {
            if (Emitting == false) return;

            if (Vector2.Distance(_latestPosition, transform.position) < _distanceBetweenShadows) return;

            _latestPosition = transform.position;

            SpawnShadow();
        }

        private void SpawnShadow()
        {
            var shadow = Instantiate(_shadowPrefab, transform.position, transform.rotation, _pool.transform)
                .GetComponent<SpriteRenderer>();

            shadow.transform.localScale = transform.localScale;
            shadow.transform.position = _spriteRenderer.transform.position;
            shadow.drawMode = _spriteRenderer.drawMode;
            shadow.flipX = _spriteRenderer.flipX;
            shadow.flipY = _spriteRenderer.flipY;
            shadow.sprite = _spriteRenderer.sprite;
            shadow.size = _spriteRenderer.size;
            shadow.color = _color;

            if (SmoothAttenuation == false)
            {
                Destroy(shadow.gameObject, _destroyTime);
            }
            else
            {
                var tween = shadow.DOFade(0f, _destroyTime);
                
                tween.onComplete += () => Destroy(shadow.gameObject);
            }
        }
    }
}