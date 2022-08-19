using UnityEngine;
using UnityEngine.UI;

namespace Kato.AdvancedProceduralUI
{
    [ExecuteInEditMode]
    [DisallowMultipleComponent]
    [AddComponentMenu("UI/APImage")]
    public sealed partial class APImage : Image
    {
        [SerializeField]
        private float _falloffDistance = 0.5f;
        
        [SerializeField]
        private float _borderWidth = 0f;
        
        public APImageModifier Modifier
        {
            get
            {
                if (_modifier) return _modifier;

                _modifier = TryGetComponent(out APImageModifier modifier) 
                    ? modifier 
                    : null;

                return _modifier;
            }
            private set => _modifier = value;
        }
        
        public float FalloffDistance
        {
            get => _falloffDistance;
            set
            {
                _falloffDistance = value < 0 ? 0 : value;
                base.SetVerticesDirty();
            }
        }
        
        public float BorderWidth
        {
            get => _borderWidth;
            set
            {
                _borderWidth = value < 0 ? 0 : value;
                base.SetVerticesDirty();
            }
        }
        
        public override Material material
        {
            get => base.m_Material ? base.material : BasicMaterialInstance;
            set => base.material = value;
        }

        private static Material BasicMaterialInstance => _materialInstance ??= 
            new Material(Shader.Find("UI/Advanced Procedural Image"));
        
        private APImageModifier _modifier;
        private static Material _materialInstance;

        protected override void OnEnable()
        {
            base.OnEnable();
            
            this.SetNecessaryTexCoords();
            
            preserveAspect = false;
            material = null;
        }
        
        protected override void OnPopulateMesh(VertexHelper toFill)
        {
            base.OnPopulateMesh(toFill);
            
            EncodeVertices(toFill, CalculateData());
        }
        
        protected override void OnTransformParentChanged()
        {
            base.OnTransformParentChanged();
            
            this.SetNecessaryTexCoords();
        }
        
        public void SelectModifier<TModifier>() where TModifier : APImageModifier
        {
            SelectModifier(typeof(TModifier));
        }
        
        public void SelectModifier(System.Type modType)
        {
            if (Modifier)
            {
                if (TryGetComponent(out APImageModifier lastModifier)) DestroyImmediate(lastModifier);
            }
            
            if (modType != typeof(NoneModifier))
            {
                Modifier = (APImageModifier) gameObject.AddComponent(modType);
            }
            
            base.SetAllDirty();
        }
        
        private APImageData CalculateData()
        {
            var rect = base.GetPixelAdjustedRect();
            var pixelSize = 1f / FalloffDistance;

            var radius = Modifier 
                ? this.CorrectRadius(Modifier.Calculate(rect))
                : Vector4.zero;

            var minSide = Mathf.Min(rect.width, rect.height);

            return new APImageData(
                rect.width + FalloffDistance, rect.height + FalloffDistance, 
                BorderWidth / minSide * 2, FalloffDistance, 
                radius / minSide, pixelSize);
        }
        
        private void EncodeVertices(VertexHelper vertexHelper, APImageData data)
        {
            var vertex = new UIVertex();

            var uv1 = new Vector2(data.Width, data.Height);
            var uv2 = new Vector2(
                APImageUtility.EncodeFloat(data.Radius.x, data.Radius.y), 
                APImageUtility.EncodeFloat(data.Radius.z, data.Radius.w));
            var uv3 = new Vector2(data.BorderWidth == 0 ? 1 : Mathf.Clamp01(data.BorderWidth), data.PixelSize);
            
            for (var i = 0; i < vertexHelper.currentVertCount; i++)
            {
                vertexHelper.PopulateUIVertex(ref vertex, i);
                
                vertex.position += ((Vector3) vertex.uv0 - Vector3.one * 0.5f) * data.FalloffDistance;
                
                vertex.uv1 = uv1;
                vertex.uv2 = uv2;
                vertex.uv3 = uv3;
                
                vertexHelper.SetUIVertex(vertex, i);
            }
        }
        
        public sealed class NoneModifier : APImageModifier
        {
            public override Vector4 Calculate(Rect imageRect) => Vector4.zero;
        }
        
        public readonly struct APImageData
        {
            public readonly float Width;
            public readonly float Height;
            public readonly float BorderWidth;
            public readonly float FalloffDistance;
            public readonly Vector4 Radius;
            public readonly float PixelSize;
            
            public APImageData(float width, float height, float borderWidth, float falloffDistance, Vector4 radius, float pixelSize)
            {
                Width = width;
                Height = height;
                BorderWidth = borderWidth;
                FalloffDistance = falloffDistance;
                Radius = radius;
                PixelSize = pixelSize;
            }
        }
    }
}