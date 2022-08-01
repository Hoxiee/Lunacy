using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.AnimatedValues;
using UnityEditor.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Kato.AdvancedProceduralUI.Editor
{
    // [CanEditMultipleObjects]
    [CustomEditor(typeof(APImage), true)]
    public class APImageEditor : ImageEditor
    {
        private SerializedProperty _borderWidth;
        private SerializedProperty _falloffDistance;

        private SerializedProperty _imageType;
        private SerializedProperty _fillMethod;
        private SerializedProperty _fillOrigin;
        private SerializedProperty _fillAmount;
        private SerializedProperty _fillClockwise;
        private SerializedProperty _sprite;

        private AnimBool _showFilled;
        private AnimBool _showImage;
        private AnimBool _showConfiguration;
        private AnimBool _showRaycastAndMask;
        
        private readonly GUIContent _spriteTypeContent = new GUIContent("Image Type");
        private readonly GUIContent _clockwiseContent = new GUIContent("Clockwise");

        private GUIStyle _boxGUIStyle;
        private GUIStyle _foldoutGUIStyle;

        private byte _selectedModifierId;
        
        private const string EditorPrefsShowImage = "APImage_showImage";
        private const string EditorPrefsShowConfiguration = "APImage_showConfiguration";
        private const string EditorPrefsShowRaycastAndMask = "APImage_showRaycastAndMask";
        
        private static List<Type> _modifierTypes;
        
        #region Overrides

        protected override void OnEnable()
        {
            base.OnEnable();

            _borderWidth = serializedObject.FindProperty("_borderWidth");
            _falloffDistance = serializedObject.FindProperty("_falloffDistance");

            _imageType = serializedObject.FindProperty("m_Type");
            _fillMethod = serializedObject.FindProperty("m_FillMethod");
            _fillOrigin = serializedObject.FindProperty("m_FillOrigin");
            _fillClockwise = serializedObject.FindProperty("m_FillClockwise");
            _fillAmount = serializedObject.FindProperty("m_FillAmount");
            _sprite = serializedObject.FindProperty("m_Sprite");

            _showFilled = new AnimBool((Image.Type) _imageType.enumValueIndex == Image.Type.Filled, Repaint);
            _showImage = new AnimBool(EditorPrefs.GetBool(EditorPrefsShowImage, true), Repaint);
            _showConfiguration = new AnimBool(EditorPrefs.GetBool(EditorPrefsShowConfiguration, true), Repaint);
            _showRaycastAndMask = new AnimBool(EditorPrefs.GetBool(EditorPrefsShowRaycastAndMask, true), Repaint);

            _modifierTypes = Assembly
                .GetAssembly(typeof(APImageModifier))
                .GetTypes()
                .Where(t => t.IsClass && !t.IsAbstract && t.IsSubclassOf(typeof(APImageModifier)))
                .ToList();
            _modifierTypes.MoveItemToFirst(_modifierTypes.FindIndex(i => i == typeof(APImage.NoneModifier)));

            if (((APImage) target).TryGetComponent(out APImageModifier modifier))
            {
                _selectedModifierId = (byte) _modifierTypes.FindIndex(i => i == modifier.GetType());
            }

            EditorApplication.update += UpdateImage;
        }

        protected override void OnDisable()
        {
            base.OnDisable();

            EditorApplication.update -= UpdateImage;
        }

        public override void OnInspectorGUI()
        {
            InitializeGUIStyles();

            serializedObject.Update();

            TitleGUI();
            ImageGUI();
            ConfigurationGUI();
            RaycastAndMaskGUI();

            serializedObject.ApplyModifiedProperties();
        }
        
        #endregion
        
        #region GUIs
        
        private void TitleGUI()
        {
            EditorGUILayout.BeginVertical(_boxGUIStyle);
            {
                EditorGUILayout.LabelField("Advanced Procedural Image", new GUIStyle
                {
                    normal = { textColor = new Color32(220, 220, 220, 255) },
                    alignment = TextAnchor.MiddleCenter,
                    fontStyle = FontStyle.Bold,
                    fontSize = 18
                });
            }
            EditorGUILayout.EndVertical();
        }
        
        private void ImageGUI()
        {
            EditorGUILayout.BeginVertical(_boxGUIStyle);
            {
                var foldoutContent = _showImage.target ? "Image" : "Image ...";
                
                _showImage.target = 
                    EditorGUILayout.Foldout(_showImage.target, foldoutContent, true, _foldoutGUIStyle);
                
                if (_showImage.value != _showImage.target)
                {
                    EditorPrefs.SetBool(EditorPrefsShowImage, _showImage.target);
                }
                
                if (EditorGUILayout.BeginFadeGroup(_showImage.faded))
                {
                    RenderFaded();
                }
                EditorGUILayout.EndFadeGroup();
            }
            EditorGUILayout.EndVertical();
            
            void RenderFaded()
            {
                EditorGUI.indentLevel++;
                {
                    // EditorGUILayout.PropertyField(_sprite, new GUIContent("Sprite"));
                    // EditorGUILayout.PropertyField(m_Color);
                    APSpriteGUI();
                    EditorGUILayout.Space();
                    APImageTypeGUI();
                }
                EditorGUI.indentLevel--;
            }
        }

        private void ConfigurationGUI()
        {
            EditorGUILayout.BeginVertical(_boxGUIStyle);
            {
                var foldoutContent = _showConfiguration.target ? "Configuration" : "Configuration ...";
                
                _showConfiguration.target = 
                    EditorGUILayout.Foldout(_showConfiguration.target, foldoutContent, true, _foldoutGUIStyle);
                
                if (_showConfiguration.value != _showConfiguration.target)
                {
                    EditorPrefs.SetBool(EditorPrefsShowConfiguration, _showConfiguration.target);
                }
                
                if (EditorGUILayout.BeginFadeGroup(_showConfiguration.faded))
                {
                    RenderFaded();
                }
                EditorGUILayout.EndFadeGroup();
            }
            EditorGUILayout.EndVertical();

            void RenderFaded()
            {
                EditorGUI.indentLevel++;
                {
                    ModifiersGUI();

                    EditorGUILayout.Space();

                    EditorGUILayout.PropertyField(_borderWidth);
                    EditorGUILayout.PropertyField(_falloffDistance);
                }
                EditorGUI.indentLevel--;
            }
        }

        private void RaycastAndMaskGUI()
        {
            EditorGUILayout.BeginVertical(_boxGUIStyle);
            {
                var foldoutContent = _showRaycastAndMask.value ? "Raycast & Mask" : "Raycast & Mask ...";
                
                _showRaycastAndMask.target = 
                    EditorGUILayout.Foldout(_showRaycastAndMask.target, foldoutContent, true, _foldoutGUIStyle);
                
                if (_showRaycastAndMask.value != _showRaycastAndMask.target)
                {
                    EditorPrefs.SetBool(EditorPrefsShowRaycastAndMask, _showRaycastAndMask.target);
                }
                
                if (EditorGUILayout.BeginFadeGroup(_showRaycastAndMask.faded))
                {
                    RenderFaded();
                }
                EditorGUILayout.EndFadeGroup();
            }
            EditorGUILayout.EndVertical();
            
            void RenderFaded()
            {
                EditorGUI.indentLevel++;
                {
                    EditorGUILayout.PropertyField(m_RaycastTarget);
                    EditorGUILayout.PropertyField(m_RaycastPadding);
                    EditorGUILayout.Space();
                    EditorGUILayout.PropertyField(m_Maskable);
                }
                EditorGUI.indentLevel--;
            }
        }
        
        private void APSpriteGUI()
        {
            if (_sprite.hasMultipleDifferentValues)
            {
                EditorGUILayout.PropertyField(_sprite);
            }
            else
            {
                var sprite = (Sprite) EditorGUILayout.ObjectField(
                    "Sprite",
                    APImageUtility.IsEmptySprite((Sprite) _sprite.objectReferenceValue) ? null : _sprite.objectReferenceValue, 
                    typeof(Sprite), false, GUILayout.Height(18));
                
                _sprite.objectReferenceValue = sprite ? sprite : APImageUtility.EmptySprite;
            }
        
            EditorGUILayout.PropertyField(m_Color);
        }
        
        private void APImageTypeGUI()
        {
            RenderImageType();

            var typeEnum = (Image.Type) _imageType.enumValueIndex;
            
            _showFilled.target = !_imageType.hasMultipleDifferentValues && typeEnum == Image.Type.Filled;
            
            if (EditorGUILayout.BeginFadeGroup(_showFilled.faded))
            {
                RenderFaded();
            }
            EditorGUILayout.EndFadeGroup();

            void RenderImageType()
            {
                if (_imageType.hasMultipleDifferentValues)
                {
                    var idx = Convert.ToInt32(
                        EditorGUILayout.EnumPopup(_spriteTypeContent, (ImageType) (-1)));

                    if (idx != -1)
                    {
                        _imageType.enumValueIndex = idx;
                    }
                }
                else
                {
                    _imageType.enumValueIndex = Convert.ToInt32(
                        EditorGUILayout.EnumPopup(_spriteTypeContent, (ImageType) _imageType.enumValueIndex));
                }
            }

            void RenderFaded()
            {
                EditorGUI.indentLevel++;
                {
                    EditorGUI.BeginChangeCheck();

                    EditorGUILayout.PropertyField(_fillMethod);

                    if (EditorGUI.EndChangeCheck())
                    {
                        _fillOrigin.intValue = 0;
                    }

                    _fillOrigin.intValue = (Image.FillMethod) _fillMethod.enumValueIndex switch
                    {
                        Image.FillMethod.Horizontal => (int) (Image.OriginHorizontal) EditorGUILayout.EnumPopup(
                            "Fill Origin", (Image.OriginHorizontal) _fillOrigin.intValue),
                        Image.FillMethod.Vertical => (int) (Image.OriginVertical) EditorGUILayout.EnumPopup(
                            "Fill Origin", (Image.OriginVertical) _fillOrigin.intValue),
                        Image.FillMethod.Radial90 => (int) (Image.Origin90) EditorGUILayout.EnumPopup(
                            "Fill Origin", (Image.Origin90) _fillOrigin.intValue),
                        Image.FillMethod.Radial180 => (int) (Image.Origin180) EditorGUILayout.EnumPopup(
                            "Fill Origin", (Image.Origin180) _fillOrigin.intValue),
                        Image.FillMethod.Radial360 => (int) (Image.Origin360) EditorGUILayout.EnumPopup(
                            "Fill Origin", (Image.Origin360) _fillOrigin.intValue),
                        _ => _fillOrigin.intValue
                    };

                    EditorGUILayout.PropertyField(_fillAmount);

                    if ((Image.FillMethod) _fillMethod.enumValueIndex > Image.FillMethod.Vertical)
                    {
                        EditorGUILayout.PropertyField(_fillClockwise, _clockwiseContent);
                    }
                }
                EditorGUI.indentLevel--;
            }
        }

        private void ModifiersGUI()
        {
            var contents = new GUIContent[_modifierTypes.Count];
            for (var i = 0; i < contents.Length; i++)
            {
                contents[i] = new GUIContent(_modifierTypes[i].Name.Replace("Modifier", string.Empty));
            }

            var index = EditorGUILayout.Popup(new GUIContent("Modifier"), _selectedModifierId, contents);

            if (_selectedModifierId != index)
            {
                _selectedModifierId = (byte) index;

                foreach (var item in targets)
                {
                    ((APImage) item).SelectModifier(_modifierTypes[_selectedModifierId]);
                }

                GUIUtility.ExitGUI();
            }
        }
        
        #endregion
        
        private void InitializeGUIStyles()
        {
            _boxGUIStyle = new GUIStyle(GUI.skin.box)
            {
                padding = {left = 5}
            };
            
            _foldoutGUIStyle = new GUIStyle(EditorStyles.boldLabel)
            {
                padding = { left = 12 }
            };
        }
        
        private void UpdateImage()
        {
            if (target != null)
            {
                ((APImage) target).Update();
            }
            else
            {
                EditorApplication.update -= UpdateImage;
            }
        }

        private enum ImageType
        {
            Simple = 0,
            Filled = 3,
        }
    }
}