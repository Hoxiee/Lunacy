using System.Text.RegularExpressions;
using UnityEngine;

namespace Kato.PlayerPrefs
{
    public static partial class LunacyPrefs
    {
        public static void SetResolution(string key, Resolution value)
        {
            SetString(key, value.ToString());
        }
        
        public static Resolution GetResolution(string key, Resolution defaultValue = default)
        {
            var resolutionString = GetString(key, defaultValue.ToString());
            
            var resolutionMatch = Regex.Match(resolutionString, @"^([0-9]+)\s?x\s?([0-9]+)\s?@\s?([0-9]+)(?:[Hh][Zz])?$");
            
            if (!resolutionMatch.Success)
            {
                #if DEVELOPMENT_BUILD || UNITY_DEBUG
                Debug.LogWarning(
                    $"PlayerPrefs <color=yellow>\"{key}\"</color> value is incorrect <color=red>\"{resolutionString}\"</color>");
                #endif
                
                DeleteKey(key);
                return default;
            }
            
            var resolution = new Resolution
            {
                width = int.Parse(resolutionMatch.Groups[1].Value),
                height = int.Parse(resolutionMatch.Groups[2].Value),
                refreshRate = int.Parse(resolutionMatch.Groups[3].Value)
            };
            
            return resolution;
        }
    }
}