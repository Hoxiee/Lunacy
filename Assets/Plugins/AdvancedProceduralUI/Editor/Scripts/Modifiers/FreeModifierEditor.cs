using UnityEditor;
using UnityEngine;

namespace Kato.AdvancedProceduralUI.Editor.Modifiers
{
    [CustomEditor(typeof(AdvancedProceduralUI.Modifiers.FreeModifier), true)]
    [CanEditMultipleObjects]
    public class FreeModifierEditor : UnityEditor.Editor
    {
        private SerializedProperty _script;
        private SerializedProperty _x;
        private SerializedProperty _y;
        private SerializedProperty _z;
        private SerializedProperty _w;

        private void OnEnable()
        {
            _script = serializedObject.FindProperty("m_Script");
            _x = serializedObject.FindProperty("_radius.x");
            _y = serializedObject.FindProperty("_radius.y");
            _z = serializedObject.FindProperty("_radius.z");
            _w = serializedObject.FindProperty("_radius.w");
        }
        
        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            ScriptGUI();
            RadiusGUI();
            
            serializedObject.ApplyModifiedProperties();
        }
        
        private void ScriptGUI()
        {
            GUI.enabled = false;
            EditorGUILayout.PropertyField(_script);
            GUI.enabled = true;
        }

        private void RadiusGUI()
        {
            EditorGUILayout.BeginHorizontal(GUI.skin.box);
            {
                EditorGUILayout.PropertyField(_x, new GUIContent("Top Left"));
                EditorGUILayout.Space(8);
                EditorGUILayout.PropertyField(_y, new GUIContent("Top Right"));
                
            }
            EditorGUILayout.EndHorizontal();
            
            EditorGUILayout.BeginHorizontal(GUI.skin.box);
            {
                EditorGUILayout.PropertyField(_w, new GUIContent("Bottom Left"));
                EditorGUILayout.Space(8);
                EditorGUILayout.PropertyField(_z, new GUIContent("Bottom Right"));
            }
            EditorGUILayout.EndHorizontal();
        }
    }
}