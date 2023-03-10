using Lunacy.Runtime.Core.Services.Settings;
using UnityEditor;
using UnityEngine;

namespace LunacyEditor.Services
{
    [CustomPropertyDrawer(typeof(Setting<>))]
    public class SettingPropertyDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            EditorGUI.BeginProperty(position, label, property);
            
            var valuePos = new Rect(position.x, position.y, position.width - 44, position.height);
            var suffixPox = new Rect(position.width - 20, position.y, 50, position.height);
            
            EditorGUI.PropertyField(valuePos, property.FindPropertyRelative("_value"), label);
            EditorGUI.LabelField(suffixPox, "setting", EditorStyles.miniLabel);
            
            EditorGUI.EndProperty();
        }
    }
}