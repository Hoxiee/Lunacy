namespace Kato.PlayerPrefs
{
    public static partial class LunacyPrefs
    {
        public static void Save() => UnityEngine.PlayerPrefs.Save();
        public static void DeleteAll() => UnityEngine.PlayerPrefs.DeleteAll();
        public static void DeleteKey(string key) => UnityEngine.PlayerPrefs.DeleteKey(key);
        public static bool HasKey(string key) => UnityEngine.PlayerPrefs.HasKey(key);
    }
}