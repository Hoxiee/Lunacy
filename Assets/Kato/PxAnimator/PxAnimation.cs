using System;
using UnityEngine;
#if ODIN_INSPECTOR
using Sirenix.OdinInspector;
#endif

namespace Kato.PxAnimator
{
    [CreateAssetMenu(menuName = "Kato/Animator/Px Animation", fileName = "Animation", order = 51)]
    public class PxAnimation : ScriptableObject
    {
        [field: SerializeField]
        public string Name { get; private set; }
        
        [field: SerializeField]
        public Clip[] Clips { get; private set; }

        public PxAnimation(string name, Clip[] clips)
        {
            Name = name;
            Clips = clips;
        }

        [Serializable]
        public struct Clip
        {
            #if ODIN_INSPECTOR
            [field: SerializeField, InlineEditor(InlineEditorModes.LargePreview)]
            public Sprite Sprite { get; private set; }
            
            [field: SerializeField]
            public Vector2 Offset { get; private set; }
            
            [field: SerializeField]
            public Vector2 Size { get; private set; }
            #else
            [field: SerializeField] public Sprite Sprite { get; private set; }
            [field: SerializeField] public Vector2 Offset { get; private set; }
            [field: SerializeField] public Vector2 Size { get; private set; }
            #endif

            public Clip(Sprite sprite, Vector2 offset, Vector2 size)
            {
                Sprite = sprite;
                Offset = offset;
                Size = size;
            }
        }
    }
}