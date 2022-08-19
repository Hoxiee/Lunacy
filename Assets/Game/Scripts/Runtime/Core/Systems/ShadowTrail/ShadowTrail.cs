using System;
using DG.Tweening;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Pool;
#if ODIN_INSPECTOR

#endif

namespace Lunacy.Runtime.Core.Systems.ShadowTrail
{
    [AddComponentMenu("Kato/Game/Shadow Trail", 36)]
    public sealed class ShadowTrail : MonoBehaviour
    {
        #region Serialized

        #if ODIN_INSPECTOR
        [FoldoutGroup("General")]
        public bool Emitting; 

        [FoldoutGroup("General")]
        public bool SmoothAttenuation;

        [Title("Base")]
        [FoldoutGroup("Config")]
        [SerializeField] 
        private Color _color = new Color32(128, 128, 128, 128);

        [FoldoutGroup("Config")]
        [SerializeField, Range(0.01f, 10f)] 
        private float _lifeTime = 0.175f;

        [Title("Spawn type")]
        [FoldoutGroup("Config")]
        [SerializeField, EnumToggleButtons]
        private SpawnType _spawnType;

        [FoldoutGroup("Config")]
        [SerializeField, Range(0.1f, 1f), ShowIf("@_spawnType == SpawnType.Distance"), LabelText("Distance Between Shadows")] 
        private float _distanceBetweenShadowSpawn = 0.2f;

        [FoldoutGroup("Config")]
        [SerializeField, Range(0.01f, 10f), ShowIf("@_spawnType == SpawnType.Time"), LabelText("Time Between Shadows")]
        private float _timeBetweenShadowSpawn = 0.1f;

        [FoldoutGroup("Object Pool")]
        [SerializeField, Range(1, 1000)]
        private int _startingShadowsInPool = 10;

        [FoldoutGroup("Object Pool")]
        [SerializeField, Range(1, 1000)]
        private int _maxShadowsInPool = 50;

        [FoldoutGroup("Components")]
        [SerializeField]
        private bool _useParentFromParent;

        [FoldoutGroup("Components")]
        [SerializeField]
        private Transform _poolParentObject;

        [FoldoutGroup("Components"), Required]
        [SerializeField]
        private GameObject _shadowPrefab;

        [FoldoutGroup("Components"), Required]
        [SerializeField]
        private SpriteRenderer _spriteRenderer;

        [FoldoutGroup("Components")]
        [SerializeField]
        private Transform _shadowTransformTarget;
        
        #endif

        #if !ODIN_INSPECTOR
        
        [Header("General")]
        public bool Emitting;
        public bool SmoothAttenuation;

        [Header("Config")]
        [SerializeField] private SpawnType _spawnType;
        [SerializeField] private Color _color = new Color32(128, 128, 128, 128);
        [SerializeField] private float _distanceBetweenShadowSpawn = 0.2f;
        [SerializeField] private float _timeBetweenShadowSpawn = 0.1f;
        [SerializeField] private float _lifeTime = 0.175f;

        [Header("Object Pool")]
        [SerializeField, Range(1, 1000)] private int _startingShadowsInPool = 10;
        [SerializeField, Range(1, 1000)] private int _maxShadowsInPool = 50;

        [Header("Components")]
        [SerializeField] private bool _useParentFromParent;
        [SerializeField] private Transform _poolParentObject;
        [SerializeField] private GameObject _shadowPrefab;
        [SerializeField] private SpriteRenderer _spriteRenderer;
        [SerializeField]private Transform _shadowTransformTarget;
        
        #endif
        
        #endregion

        private ObjectPool<GameObject> _shadowPool;
        private float _remainingTime;
        private Vector2 _latestPosition = Vector2.zero;

        private void Awake()
        {
            _spriteRenderer ??= GetComponent<SpriteRenderer>();
            _spriteRenderer ??= GetComponentInChildren<SpriteRenderer>();

            if (_spriteRenderer == null)
            {
                throw new UnityException("ShadowTrail couldn't work without SpriteRenderer");
            }

            SetUpShadowPool();
        }

        private void OnDestroy()
        {
            _shadowPool.Dispose();
            if (_poolParentObject) Destroy(_poolParentObject.gameObject);
        }

        private void LateUpdate()
        {
            if (Emitting == false) return;

            switch (_spawnType)
            {
                case SpawnType.Distance:
                    SpawnShadowWithDistance();
                    break;
                case SpawnType.Time:
                    SpawnShadowWithTime();
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
        
        private void SpawnShadowWithDistance()
        {
            if (Vector2.Distance(_latestPosition, transform.position) < _distanceBetweenShadowSpawn) return;

            _latestPosition = transform.position;

            SpawnShadow();
        }

        private void SpawnShadowWithTime()
        {
            if ((_remainingTime -= Time.deltaTime) > 0) return;
            
            _remainingTime = _timeBetweenShadowSpawn;

            SpawnShadow();
        }

        private void SpawnShadow()
        {
            var shadow = _shadowPool.Get().GetComponent<SpriteRenderer>();

            SetShadowValues(shadow, _shadowTransformTarget);

            if (SmoothAttenuation == false)
                _shadowPool.Release(shadow.gameObject);
            else
                shadow.DOFade(0f, _lifeTime).onComplete += () => _shadowPool.Release(shadow.gameObject);
        }

        private void SetUpShadowPool()
        {
            var cachedPoolParentObject = _poolParentObject;

            _poolParentObject = new GameObject("Shadow Pool").transform;

            if (cachedPoolParentObject != null)
            {
                _poolParentObject.parent = _useParentFromParent ? cachedPoolParentObject.parent : cachedPoolParentObject;
            }

            _shadowPool = new ObjectPool<GameObject>(
                () => Instantiate(_shadowPrefab, _poolParentObject),
                obj => obj.SetActive(true),
                obj => obj.SetActive(false),
                Destroy, false, _startingShadowsInPool, _maxShadowsInPool);
        }

        private void SetShadowValues(SpriteRenderer shadowRenderer, Transform transformTarget = null)
        {
            shadowRenderer.transform.localScale = transformTarget == null
                ? _spriteRenderer.transform.localScale
                : new Vector3(
                    Mathf.Abs(_spriteRenderer.transform.localScale.x) * transformTarget.localScale.x,
                    Mathf.Abs(_spriteRenderer.transform.localScale.y) * transformTarget.localScale.y, 1);
            
            shadowRenderer.transform.position = _spriteRenderer.transform.position;
            
            shadowRenderer.flipX = _spriteRenderer.flipX;
            shadowRenderer.flipY = _spriteRenderer.flipY;
            
            shadowRenderer.drawMode = _spriteRenderer.drawMode;
            shadowRenderer.sprite = _spriteRenderer.sprite;
            shadowRenderer.size = _spriteRenderer.size;
            shadowRenderer.color = _color;
        }
        
        private enum SpawnType
        {
            Distance,
            Time,
        }
    }
}