using DG.Tweening;
using UnityEngine;

namespace Lunacy.Gameplay.Camera
{
    [RequireComponent(typeof(UnityEngine.Camera))]
    public sealed class CameraFollowing : MonoBehaviour
    {
        [field: SerializeField] public bool IsFollow { get; set; } = true;
        
        [field: Header("General")]
        [field: SerializeField] public Transform Target { get; private set; }

        [field: Header("Config")]
        [field: SerializeField] public float SmoothTime { get; private set; } = 0.5f;
        [field: SerializeField] public Vector3 Offset { get; private set; } = new(0, 0, -10);
        [field: SerializeField] public float Zoom { get; private set; } = 5;

        public UnityEngine.Camera Camera { get; private set; }

        private Vector3 _velocity;

        private void Awake()
        {
            Camera = GetComponent<UnityEngine.Camera>();
        }

        private void Start()
        {
            ChangeZoom(Zoom);
        }

        private void LateUpdate()
        {
            if (IsFollow)
            {
                Follow();
            }
        }

        public void ChangeZoom(float value)
        {
            Camera.DOOrthoSize(value, 0.5f);
        }

        public void ChangeTarget(Transform newTarget)
        {
            if (newTarget == false || Target.GetInstanceID() == newTarget.GetInstanceID()) return;

            Target = newTarget;
        }

        private void Follow()
        {
            if (Target == false) return;

            transform.position =
                Vector3.SmoothDamp(transform.position, Target.position + Offset, ref _velocity, SmoothTime);
        }
    }
}
