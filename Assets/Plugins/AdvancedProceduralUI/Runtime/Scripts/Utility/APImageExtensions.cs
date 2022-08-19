using UnityEngine;

namespace Kato.AdvancedProceduralUI
{
    public static class APImageExtensions
    {
        public static Vector4 CorrectRadius(this APImage apImage, Vector4 vector)
        {
            var rect = apImage.rectTransform.rect;
            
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
        
        public static void SetNecessaryTexCoords(this APImage apImage)
        {
            var cv = apImage.GetComponentInParent<Canvas>();
            
            if (cv != null)
            {
                cv.additionalShaderChannels |=
                    AdditionalCanvasShaderChannels.TexCoord1 |
                    AdditionalCanvasShaderChannels.TexCoord2 |
                    AdditionalCanvasShaderChannels.TexCoord3;
            }
        }
    }
}