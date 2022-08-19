using System.Text.RegularExpressions;
using UnityEngine;

namespace Kato.PlayerPrefs
{
    public static partial class LunacyPrefs
    {
        public static void SetVector3Int(string key, Vector3Int value)
        {
            SetString(key, value.ToString());
        }

        public static Vector3Int GetVector3Int(string key, Vector3Int defaultValue = default)
        {
            var vectorString = GetString(key, defaultValue.ToString());

            var vectorMatch = Regex.Match(vectorString, @"^\(([0-9]+),\s?([0-9]+),\s?([0-9]+)\)$");

            if (!vectorMatch.Success)
            {
                #if DEVELOPMENT_BUILD || UNITY_DEBUG
                Debug.LogWarning(
                    $"PlayerPrefs <color=yellow>\"{key}\"</color> value is incorrect <color=red>\"{vectorString}\"</color>");
                #endif

                DeleteKey(key);
                return default;
            }

            return new Vector3Int(
                int.Parse(vectorMatch.Groups[1].Value), 
                int.Parse(vectorMatch.Groups[2].Value),
                int.Parse(vectorMatch.Groups[3].Value));
        }
    }
}