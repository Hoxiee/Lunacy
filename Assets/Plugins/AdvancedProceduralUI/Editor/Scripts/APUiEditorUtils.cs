using UnityEditor;
using UnityEngine;

namespace Kato.AdvancedProceduralUI.Editor
{
    public sealed class APUiEditorUtils : UnityEditor.Editor
    {
        [MenuItem("GameObject/UI/APImage")]
        public static void AddProceduralImage()
        {
            var gameObject = new GameObject("APImage");

            gameObject.AddComponent<APImage>();
            gameObject.layer = LayerMask.NameToLayer("UI");

            if (Selection.activeGameObject && Selection.activeGameObject.GetComponentInParent<Canvas>())
            {
                gameObject.transform.SetParent(Selection.activeTransform, false);

                Selection.activeGameObject = gameObject;
            }
            else
            {
                var canvas = FindObjectOfType<Canvas>();

                if (!canvas)
                {
                    EditorApplication.ExecuteMenuItem("GameObject/UI/Canvas");
                }
                
                canvas.additionalShaderChannels |= 
                    AdditionalCanvasShaderChannels.TexCoord1 | 
                    AdditionalCanvasShaderChannels.TexCoord2 | 
                    AdditionalCanvasShaderChannels.TexCoord3;
                
                canvas.transform.SetParent(canvas.transform, false);

                Selection.activeGameObject = gameObject;
            }
        }
    }
}