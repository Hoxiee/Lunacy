using System;
using System.Text.RegularExpressions;
using UnityEngine;

namespace Kato.PlayerPrefs
{
    public static partial class LunacyPrefs
    {
        public static void SetEnum<T>(string key, T value) where T : Enum
        {
            SetString(key, $"{value.GetType().Name} {value.ToString()}");
        }

        public static TEnum GetEnum<TEnum>(string key, TEnum defaultValue = default)
        {
            if (typeof(TEnum).BaseType != typeof(Enum))
            {
                #if DEVELOPMENT_BUILD || UNITY_DEBUG
                Debug.LogError($"GetEnum<T> accepts only Enum");
                #endif
                
                return default;
            }
            
            
            Debug.Log($"AFTER ENUM: {key} ({HasKey(key)})");
            var enumString = GetString(key, $"{defaultValue.GetType().Name} {defaultValue.ToString()}");
            Debug.Log("ENUM: " + enumString);
            
            var enumMatch = Regex.Match(enumString, @"^([a-zA-Z]{1}[\w0-9]*)\s+([\w0-9]+)$");
            
            if (!enumMatch.Success)
            {
                #if DEVELOPMENT_BUILD || UNITY_DEBUG
                Debug.LogWarning(
                    $"PlayerPrefs <color=yellow>\"{key}\"</color> value is incorrect <color=red>\"{enumString}\"</color>");
                #endif
                
                DeleteKey(key);
                return default;
            }

            if (typeof(TEnum).Name != enumMatch.Groups[1].Value)
            {
                #if DEVELOPMENT_BUILD || UNITY_DEBUG
                Debug.LogError($"PlayerPrefs <color=yellow>\"{key}\"</color> contains another Enum Type ({typeof(TEnum).Name} => {enumMatch.Groups[1].Value})");
                #endif
                
                return default;
            }
            
            return (TEnum) Enum.Parse(typeof(TEnum), enumMatch.Groups[2].Value, true);
        }
    }
}