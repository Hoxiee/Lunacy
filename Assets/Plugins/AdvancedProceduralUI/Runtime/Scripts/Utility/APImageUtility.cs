using System.Collections.Generic;
using UnityEngine;

namespace Kato.AdvancedProceduralUI
{
    public static class APImageUtility
    {
        private static Sprite _emptySprite;
        
        public static Sprite EmptySprite => _emptySprite ??= Resources.Load<Sprite>("APUi_Empty_Sprite");
        
        public static bool IsEmptySprite(Sprite sprite)
        {
            return EmptySprite == sprite;
        }
        
        public static float EncodeFloat(float a, float b)
        {
            const float max = ushort.MaxValue;
            
            return Vector2.Dot(
                new Vector2(Mathf.Floor(a * (max - 1)) / max, Mathf.Floor(b * (max - 1)) / max),
                new Vector2(1f, 1f / max));
        }
        
        public static void MoveItemToFirst<T>(this List<T> list, int index)
        {
            var item = list[index];
            
            for (var i = index; i > 0; i--)
            {
                list[i] = list[i - 1];
            }
            
            list[0] = item;
        }
    }
}