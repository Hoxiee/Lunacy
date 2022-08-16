using UnityEngine;

namespace Lunacy.Runtime.Core.Utility.Prefs
{
    public static partial class LunacyPrefs
    {
        public static void Save() => PlayerPrefs.Save();
        public static void DeleteAll() => PlayerPrefs.DeleteAll();
        public static void DeleteKey(string key) => PlayerPrefs.DeleteKey(key);
        public static bool HasKey(string key) => PlayerPrefs.HasKey(key);
        
        public static void SetInt(string key, int value) => PlayerPrefs.SetInt(key, value);
        public static void SetFloat(string key, float value) => PlayerPrefs.SetFloat(key, value);
        public static void SetString(string key, string value) => PlayerPrefs.SetString(key, value);
        
        public static int GetInt(string key, int defaultValue = default) => PlayerPrefs.GetInt(key, defaultValue);
        public static float GetFloat(string key, float defaultValue = default) => PlayerPrefs.GetFloat(key, defaultValue);
        public static string GetString(string key, string defaultValue = default) => PlayerPrefs.GetString(key, defaultValue);
    }
}