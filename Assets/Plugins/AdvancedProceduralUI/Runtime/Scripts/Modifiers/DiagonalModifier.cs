using UnityEngine;

namespace Kato.AdvancedProceduralUI.Modifiers
{
    public sealed class DiagonalModifier : APImageModifier
    {
        [SerializeField] private float _radius;
        [SerializeField] private DiagonalDirection _direction;
        
        public float Radius
        {
            get => _radius;
            set
            {
                _radius = value;
                Graphic.SetVerticesDirty();
            }
        }
        
        public DiagonalDirection Direction
        {
            get => _direction;
            set => _direction = value;
        }
        
        public override Vector4 Calculate(Rect imageRect)
        {
            return _direction switch
            {
                DiagonalDirection.TopLeftAndBottomRight => new Vector4(_radius, 0f, _radius, 0f),
                DiagonalDirection.TopRightAndBottomLeft => new Vector4(0f, _radius, 0f, _radius),
                _ =>                                       Vector4.zero
            };
        }
        
        public enum DiagonalDirection
        {
            TopLeftAndBottomRight,
            TopRightAndBottomLeft,
        }
    }
}