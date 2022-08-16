using System;
using System.Text.RegularExpressions;
using UnityEngine;

namespace Lunacy.Runtime.Core.Utility.Prefs
{
    public static partial class LunacyPrefs
    {
        public static void SetEnum<T>(string key, T value) where T : Enum
        {
            SetString(key, $"{value.GetType().Name} {value.ToString()}");
        }
        
        public static T GetEnum<T>(string key, T defaultValue = default)
        {
            if (typeof(T) != typeof(Enum))
            {
                #if UNITY_DEBUG
                Debug.LogError($"GetEnum<T> accepts only Enum");
                #endif
                
                return default;
            }
            
            var enumString = GetString(key, $"{defaultValue.GetType().Name} {defaultValue.ToString()}");
            
            var enumMatch = Regex.Match(enumString, @"^([a-zA-Z]{1}[\w]*)\s+([0-9]+)$");

            if (!enumMatch.Success)
            {
                #if UNITY_DEBUG
                Debug.LogWarning(
                    $"PlayerPrefs <color=yellow>\"{key}\"</color> value is incorrect <color=red>\"{enumString}\"</color>");
                #endif
                
                DeleteKey(key);
                return default;
            }

            if (typeof(T).Name != enumMatch.Groups[1].Value)
            {
                #if UNITY_DEBUG
                Debug.LogError($"PlayerPrefs <color=yellow>\"{key}\"</color> contains another Enum Type ({typeof(T).Name} => {enumMatch.Groups[1].Value})");
                #endif
            
                return default;
            }

            return (T) Enum.Parse(typeof(T), enumMatch.Groups[2].Value, true);
        }
    }
}