using DG.Tweening;
using UnityEngine;

namespace Kato.ShadowTrail
{
    [AddComponentMenu("Kato/Game/Shadow Trail", 36)]
    public sealed class ShadowTrail : MonoBehaviour
    {
        [Header("General")]
        [SerializeField] private bool _emitting;
        [SerializeField] private bool _smoothAttenuation;
        
        [Header("Config")]
        [SerializeField] private Color _color = new Color32(128, 128, 128, 128);
        [SerializeField] private float _distanceBetweenShadows = 0.2f;
        [SerializeField] private float _destroyTime = 0.175f;
        
        [Header("Components")]
        [SerializeField] private GameObject _shadowPrefab;
        [SerializeField] private SpriteRenderer _spriteRenderer;

        private Vector2 _latestPosition = Vector2.zero;

        private void LateUpdate()
        {
            SpawnShadowIfNeeded();
        }

        private void SpawnShadowIfNeeded()
        {
            if (_emitting == false) return;

            if (Vector2.Distance(_latestPosition, transform.position) < _distanceBetweenShadows) return;

            _latestPosition = transform.position;

            SpawnShadow();
        }

        private void SpawnShadow()
        {
            var shadow = Instantiate(_shadowPrefab, transform.position, transform.rotation);

            var shadowRenderer = shadow.GetComponent<SpriteRenderer>();
            shadow.transform.localScale = transform.localScale;
            shadow.transform.position = _spriteRenderer.transform.position * shadow.transform.localScale.x;
            shadowRenderer.sprite = _spriteRenderer.sprite;
            shadowRenderer.size = _spriteRenderer.size;
            shadowRenderer.color = _color;

            if (_smoothAttenuation == false)
            {
                Destroy(shadow, _destroyTime);
            }
            else
            {
                var tween = shadowRenderer.DOFade(0f, _destroyTime);
                
                tween.onComplete += () => Destroy(shadow);
            }
        }
    }
}