namespace Lunacy.Runtime.Core.Utility.Prefs
{
    public static partial class LunacyPrefs
    {
        public static void SetBool(string key, bool value)
        {
            SetInt(key, value ? 1 : 0);
        }
        
        public static bool GetBool(string key, bool defaultValue = default)
        {
            return GetInt(key, defaultValue ? 1 : 0) == 1;
        }
    }
}