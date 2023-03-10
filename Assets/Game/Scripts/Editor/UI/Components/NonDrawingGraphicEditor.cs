using Lunacy.Runtime.Core.Utility.Components;
using UnityEditor;
using UnityEditor.UI;
using UnityEngine;

namespace LunacyEditor.UI.Components
{
    [CanEditMultipleObjects]
    [CustomEditor(typeof(NonDrawingGraphic), false)]
    public class NonDrawingGraphicEditor : GraphicEditor
    {
        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            
            GUI.enabled = false;
            EditorGUILayout.PropertyField(m_Script);
            GUI.enabled = true;
            
            RaycastControlsGUI();
            serializedObject.ApplyModifiedProperties();
        }
    }
}