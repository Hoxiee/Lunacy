namespace Kato.PlayerPrefs
{
    public static partial class LunacyPrefs
    {
        public static void SetInt(string key, int value) => UnityEngine.PlayerPrefs.SetInt(key, value);
        public static void SetBool(string key, bool value) => SetInt(key, value ? 1 : 0);
        public static void SetFloat(string key, float value) => UnityEngine.PlayerPrefs.SetFloat(key, value);
        public static void SetString(string key, string value) => UnityEngine.PlayerPrefs.SetString(key, value);
        
        public static int GetInt(string key, int defaultValue = default) => UnityEngine.PlayerPrefs.GetInt(key, defaultValue);
        public static bool GetBool(string key, bool defaultValue = default) => GetInt(key, defaultValue ? 1 : 0) != 0;
        public static float GetFloat(string key, float defaultValue = default) => UnityEngine.PlayerPrefs.GetFloat(key, defaultValue);
        public static string GetString(string key, string defaultValue = default) => UnityEngine.PlayerPrefs.GetString(key, defaultValue);
    }
}