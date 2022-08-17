using System.Globalization;
using System.Text.RegularExpressions;
using UnityEngine;

namespace Lunacy.Runtime.Core.Utility.Prefs
{
    public static partial class LunacyPrefs
    {
        public static void SetVector2(string key, Vector2 value)
        {
            SetString(key, $"{value.x.ToString(CultureInfo.InvariantCulture)}, {value.y.ToString(CultureInfo.InvariantCulture)}");
        }
        
        public static Vector2 GetVector2(string key, Vector2 defaultValue = default)
        {
            var vectorString = GetString(key, 
                $"{defaultValue.x.ToString(CultureInfo.InvariantCulture)}, {defaultValue.y.ToString(CultureInfo.InvariantCulture)}");
            
            var vectorMatch = Regex.Match(vectorString, @"^([0-9]+[.][0-9]+)\s*,\s*([0-9]+(?>[.][0-9]+)?)$");
            
            if (!vectorMatch.Success)
            {
                #if UNITY_DEBUG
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