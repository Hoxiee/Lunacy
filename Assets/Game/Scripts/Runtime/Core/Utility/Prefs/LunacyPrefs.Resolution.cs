using System.Text.RegularExpressions;
using UnityEngine;

namespace Lunacy.Runtime.Core.Utility.Prefs
{
    public static partial class LunacyPrefs
    {
        public static void SetResolution(string key, Resolution value)
        {
            SetString(key, $"{value.width.ToString()}x{value.height.ToString()}@{value.refreshRate.ToString()}");
        }
        
        public static Resolution GetResolution(string key, Resolution defaultValue = default)
        {
            var resolutionString = GetString(key, 
                $"{defaultValue.width.ToString()}x{defaultValue.height.ToString()}@{defaultValue.refreshRate.ToString()}");
            
            var resolutionMatch = Regex.Match(resolutionString, @"^([0-9]+)x([0-9]+)@([0-9]+)$");
            
            if (!resolutionMatch.Success)
            {
                #if UNITY_DEBUG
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