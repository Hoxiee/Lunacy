using System.Text.RegularExpressions;
using UnityEngine;

namespace Lunacy.Runtime.Core.Utility.Prefs
{
    public static partial class LunacyPrefs
    {
        public static void SetVector2Int(string key, Vector2Int value)
        {
            SetString(key, $"{value.x.ToString()}, {value.y.ToString()}");
        }

        public static Vector2Int GetVector2Int(string key, Vector2Int defaultValue = default)
        {
            var vectorString = GetString(key, $"{defaultValue.x.ToString()}, {defaultValue.y.ToString()}");

            var vectorMatch = Regex.Match(vectorString, @"^([0-9]+)\s*,\s*([0-9]+)$");

            if (!vectorMatch.Success)
            {
                #if UNITY_DEBUG
                Debug.LogWarning(
                    $"PlayerPrefs <color=yellow>\"{key}\"</color> value is incorrect <color=red>\"{vectorString}\"</color>");
                #endif

                DeleteKey(key);
                return default;
            }

            return new Vector2Int(int.Parse(vectorMatch.Groups[1].Value), int.Parse(vectorMatch.Groups[2].Value));
        }
    }
}