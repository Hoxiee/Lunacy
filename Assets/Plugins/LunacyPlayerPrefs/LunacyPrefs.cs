using System;
using UnityEngine;

namespace Kato.PlayerPrefs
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
                case Vector3    v:   SetVector3(key, v);      break;
                case Vector4    v:   SetVector4(key, v);      break;
                case Vector2Int v:   SetVector2Int(key, v);   break;
                case Vector3Int v:   SetVector3Int(key, v);   break;
                case Quaternion v:   SetQuaternion(key, v);   break;
                case Resolution v:   SetResolution(key, v);   break;
                case Enum       v:   SetEnum(key, v);         break;
            }
        }
        
        public static T Get<T>(string key, T defaultValue = default)
        {
            if (typeof(T) == typeof(int)) return (T) (object) GetInt(key, (int) (object) defaultValue);
            if (typeof(T) == typeof(bool)) return (T) (object) GetBool(key, (bool) (object) defaultValue);
            if (typeof(T) == typeof(float)) return (T) (object) GetFloat(key, (float) (object) defaultValue);
            if (typeof(T) == typeof(string)) return (T) (object) GetString(key, (string) (object) defaultValue);
            if (typeof(T) == typeof(Vector2)) return (T) (object) GetVector2(key, (Vector2) (object) defaultValue);
            if (typeof(T) == typeof(Vector3)) return (T) (object) GetVector3(key, (Vector3) (object) defaultValue);
            if (typeof(T) == typeof(Vector4)) return (T) (object) GetVector4(key, (Vector4) (object) defaultValue);
            if (typeof(T) == typeof(Vector2Int)) return (T) (object) GetVector2Int(key, (Vector2Int) (object) defaultValue);
            if (typeof(T) == typeof(Vector3Int)) return (T) (object) GetVector3Int(key, (Vector3Int) (object) defaultValue);
            if (typeof(T) == typeof(Quaternion)) return (T) (object) GetQuaternion(key, (Quaternion) (object) defaultValue);
            if (typeof(T) == typeof(Resolution)) return (T) (object) GetResolution(key, (Resolution) (object) defaultValue);
            if (typeof(T) == typeof(Enum)) return GetEnum(key, defaultValue);
            if (typeof(T).BaseType == typeof(Enum)) return GetEnum(key, defaultValue);
            
            return default;
        }
    }
}