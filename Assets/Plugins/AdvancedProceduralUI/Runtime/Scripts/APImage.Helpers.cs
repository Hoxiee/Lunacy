using UnityEngine;

namespace Kato.AdvancedProceduralUI
{
    public sealed partial class APImage
    {
        private Vector4 CorrectRadius(Vector4 vector)
        {
            var rect = this.rectTransform.rect;

            vector = new Vector4(
                Mathf.Max(vector.x, 0f),
                Mathf.Max(vector.y, 0f),
                Mathf.Max(vector.z, 0f),
                Mathf.Max(vector.w, 0f));

            var scaleFactor =
                Mathf.Min(
                    Mathf.Min(
                        Mathf.Min(
                            Mathf.Min(
                                rect.width / (vector.x + vector.y),
                                rect.width / (vector.z + vector.w)),
                            rect.height / (vector.x + vector.w)),
                        rect.height / (vector.z + vector.y)),
                    1f);
            
            return vector * scaleFactor;
        }
        
        private void ResetTexCoords()
        {
            var cv = GetComponentInParent<Canvas>();

            if (cv != null)
            {
                cv.additionalShaderChannels |=
                    AdditionalCanvasShaderChannels.TexCoord1 |
                    AdditionalCanvasShaderChannels.TexCoord2 |
                    AdditionalCanvasShaderChannels.TexCoord3;
            }
        }
        
        private float EncodeFloat(float a, float b)
        {
            const float max = ushort.MaxValue;
            
            return Vector2.Dot(
                new Vector2(Mathf.Floor(a * (max - 1)) / max, Mathf.Floor(b * (max - 1)) / max),
                new Vector2(1f, 1f / max));
        }
    }
}