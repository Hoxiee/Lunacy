using System;
using UnityEngine;

namespace Lunacy.Runtime.Core.Utility.Prefs
{
    public static partial class LunacyPrefs
    {
        public static void Set<T>(string key, T value)
        {
            switch (value)
            {
                case int        v:   SetInt(key, v);          break;
                case bool       v:   SetBool(key, v);         break;
                case float      v:   SetFloat(key, v);        break;
                case string     v:   SetString(key, v);       break;
                case Vector2    v:   SetVector2(key, v);      break;
                case Vector2Int v:   SetVector2Int(key, v);   break;
                case Resolution v:   SetResolution(key, v);   break;
                case Enum       v:   SetEnum(key, v);         break;
                default:                                      break;
            }
        }
        
        public static T Get<T>(string key, T defaultValue = default)
        {
            switch (defaultValue)
            {
                case int        v:   return (T) (object) GetInt(key, v);
                case bool       v:   return (T) (object) GetBool(key, v);
                case float      v:   return (T) (object) GetFloat(key, v);
                case string     v:   return (T) (object) GetString(key, v);
                case Vector2    v:   return (T) (object) GetVector2(key, v);
                case Vector2Int v:   return (T) (object) GetVector2Int(key, v);
                case Resolution v:   return (T) (object) GetResolution(key, v);
                case Enum        :   return              GetEnum(key, defaultValue);
                default:             return              default;
            }
        }
    }
}