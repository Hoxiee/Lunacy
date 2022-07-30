using System.Collections.Generic;

namespace Kato.AdvancedProceduralUI
{
    public static class APImageUtils
    {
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