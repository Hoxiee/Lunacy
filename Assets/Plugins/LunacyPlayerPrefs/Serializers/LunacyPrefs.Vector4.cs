using System.Globalization;
using System.Text.RegularExpressions;
using UnityEngine;

namespace Kato.PlayerPrefs
{
    public static partial class LunacyPrefs
    {
        public static void SetVector4(string key, Vector4 value)
        {
            SetString(key, value.ToString("F3"));
        }
        
        public static Vector4 GetVector4(string key, Vector4 defaultValue = default)
        {
            var vectorString = GetString(key, defaultValue.ToString("F3"));
            
            var vectorMatch = Regex.Match(vectorString, 
                @"^\(([0-9]+(?>[.][0-9]+)?),\s?([0-9]+(?>[.][0-9]+)?),\s?([0-9]+(?>[.][0-9]+)?),\s?([0-9]+(?>[.][0-9]+)?)\)$");
            
            if (!vectorMatch.Success)
            {
                #if DEVELOPMENT_BUILD || UNITY_DEBUG
                Debug.LogWarning(
                    $"PlayerPrefs <color=yellow>\"{key}\"</color> value is incorrect <color=red>\"{vectorString}\"</color>");
                #endif
                
                DeleteKey(key);
                return default;
            }
            
            return new Vector4(
                float.Parse(vectorMatch.Groups[1].Value, CultureInfo.InvariantCulture.NumberFormat),
                float.Parse(vectorMatch.Groups[2].Value, CultureInfo.InvariantCulture.NumberFormat),
                float.Parse(vectorMatch.Groups[3].Value, CultureInfo.InvariantCulture.NumberFormat),
                float.Parse(vectorMatch.Groups[4].Value, CultureInfo.InvariantCulture.NumberFormat));
        }
    }
}