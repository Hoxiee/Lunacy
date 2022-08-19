using UnityEngine;

namespace Kato.AdvancedProceduralUI.Modifiers
{
    public sealed class SideModifier : APImageModifier
    {
        [SerializeField] private float _radius;
        [SerializeField] private ImageSide _side;
        
        public float Radius
        {
            get => _radius;
            set
            {
                _radius = value;
                Graphic.SetVerticesDirty();
            }
        }
        
        public ImageSide Side
        {
            get => _side;
            set => _side = value;
        }
        
        public override Vector4 Calculate(Rect imageRect)
        {
            return _side switch
            {
                ImageSide.Top =>     new Vector4(_radius, _radius, 0f, 0f),
                ImageSide.Bottom =>  new Vector4(0f, 0f, _radius, _radius),
                ImageSide.Left =>    new Vector4(_radius, 0f, 0f, _radius),
                ImageSide.Right =>   new Vector4(0f, _radius, _radius, 0f),
                _ =>                 Vector4.zero
            };
        }
        
        public enum ImageSide
        {
            Top,
            Bottom,
            Left,
            Right,
        }
    }
}