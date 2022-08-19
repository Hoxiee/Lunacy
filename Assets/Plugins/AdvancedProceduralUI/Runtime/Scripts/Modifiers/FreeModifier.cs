using UnityEngine;

namespace Kato.AdvancedProceduralUI.Modifiers
{
    public sealed class FreeModifier : APImageModifier
    {
        [SerializeField] private Vector4 _radius;

        public Vector4 Radius
        {
            get => _radius;
            set
            {
                _radius = value;
                Graphic.SetVerticesDirty();
            }
        }
        
        public override Vector4 Calculate(Rect imageRect)
        {
            return _radius;
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (_radius.x is < 0 or > 2046) _radius.x = 0;
            if (_radius.y is < 0 or > 2046) _radius.y = 0;
            if (_radius.z is < 0 or > 2046) _radius.z = 0;
            if (_radius.w is < 0 or > 2046) _radius.w = 0;
        }
#endif
    }
}