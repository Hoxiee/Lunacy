using System.Globalization;
using System.Text.RegularExpressions;
using UnityEngine;

namespace Kato.PlayerPrefs
{
    public static partial class LunacyPrefs
    {
        public static void SetVector2(string key, Vector2 value)
        {
            SetString(key, value.ToString("F3"));
        }
        
        public static Vector2 GetVector2(string key, Vector2 defaultValue = default)
        {
            var vectorString = GetString(key, defaultValue.ToString("F3"));
            
            var vectorMatch = Regex.Match(vectorString, @"^\(([0-9]+(?:[.][0-9]+)?),\s?([0-9]+(?:[.][0-9]+)?)\)$");

            if (!vectorMatch.Success)
            {
                #if DEVELOPMENT_BUILD || UNITY_DEBUG
                Debug.LogWarning(
                    $"PlayerPrefs <color=yellow>\"{key}\"</color> value is incorrect <color=red>\"{vectorString}\"</color>");
                #endif
                
                DeleteKey(key);
                return default;
            }
            
            return new Vector2(
                float.Parse(vectorMatch.Groups[1].Value, CultureInfo.InvariantCulture.NumberFormat),
                float.Parse(vectorMatch.Groups[2].Value, CultureInfo.InvariantCulture.NumberFormat));
        }
    }
}