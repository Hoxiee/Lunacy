using UnityEngine;
using UnityEngine.UI;

namespace Lunacy.Runtime.Core.Utility.Components
{
    [AddComponentMenu("Kato/UI/NonDrawingGraphic")]
    [RequireComponent(typeof(RectTransform), typeof(CanvasRenderer))]
    public class NonDrawingGraphic : MaskableGraphic
    {
        public override void SetMaterialDirty()
        {
        }

        public override void SetVerticesDirty()
        {
        }

        protected override void OnPopulateMesh(VertexHelper vh) => vh.Clear();
    }
}