using UnityEngine;

namespace Kato.AdvancedProceduralUI.Modifiers
{
    public sealed class UniformModifier : APImageModifier
    {
        [SerializeField] private float _radius;

        public float Radius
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
            return _radius * Vector4.one;
        }
    }
}