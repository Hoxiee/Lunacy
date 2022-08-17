using Lunacy.Runtime.Core.Utility.Prefs;
using UnityEditor;
using UnityEngine;

namespace Game.Scripts.Tests
{
    public static class LunacyPrefsTest
    {
        [MenuItem("Tests/LunacyPrefs")]
        public static void Test()
        {
            LunacyPrefs.Set("Test.Int", 2);
            LunacyPrefs.Set("Test.Bool", true);
            LunacyPrefs.Set("Test.Float", 1.1f);
            LunacyPrefs.Set("Test.String", "ABOBA");
            LunacyPrefs.Set("Test.Vector2", new Vector2(64.3f, 32));
            LunacyPrefs.Set("Test.Vector2Int", new Vector2Int(2, 28));
            LunacyPrefs.Set("Test.Resolution", new Resolution { width = 2, height = 3, refreshRate = 228 });
            LunacyPrefs.Set("Test.FullScreenMode", FullScreenMode.MaximizedWindow);
            
            Debug.LogWarning(LunacyPrefs.Get("Test.Int", 2));
            Debug.LogWarning(LunacyPrefs.Get("Test.Bool", true));
            Debug.LogWarning(LunacyPrefs.Get("Test.Float", 1.1f));
            Debug.LogWarning(LunacyPrefs.Get("Test.String", "Test"));
            Debug.LogWarning(LunacyPrefs.Get("Test.Vector2", new Vector2(64.3f, 32)));
            Debug.LogWarning(LunacyPrefs.Get("Test.Vector2Int", new Vector2Int(2, 28)));
            Debug.LogWarning(LunacyPrefs.Get("Test.Resolution", new Resolution { width = 2, height = 3, refreshRate = 228}));
            Debug.LogWarning(LunacyPrefs.Get("Test.FullScreenMode", FullScreenMode.MaximizedWindow));
        }
    }
}