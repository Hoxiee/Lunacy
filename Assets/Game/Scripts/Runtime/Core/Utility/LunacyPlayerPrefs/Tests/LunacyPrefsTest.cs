using Kato.PlayerPrefs;
using UnityEditor;
using UnityEngine;

namespace Game.Scripts.Tests
{
    public static class LunacyPrefsTest
    {
        [MenuItem("Lunacy/Tests/Test LunacyPrefs")]
        public static void Test()
        {
            LunacyPrefs.Set("Test.Int", 2);
            LunacyPrefs.Set("Test.Bool", true);
            LunacyPrefs.Set("Test.Float", 1.1f);
            LunacyPrefs.Set("Test.String", "ABOBA");
            LunacyPrefs.Set("Test.Vector2", new Vector2(64.3f, 32));
            LunacyPrefs.Set("Test.Vector3", new Vector3(143, .4f, 0.2228f));
            LunacyPrefs.Set("Test.Vector4", new Vector4(143, .4f, 0.2228f, 111));
            LunacyPrefs.Set("Test.Vector2Int", new Vector2Int(2, 28));
            LunacyPrefs.Set("Test.Vector3Int", new Vector3Int(99, 88, 007));
            LunacyPrefs.Set("Test.Resolution", new Resolution { width = 2, height = 3, refreshRate = 228 });
            LunacyPrefs.Set("Test.FullScreenMode", FullScreenMode.MaximizedWindow);
            
            Debug.LogWarning("Test.Int: " + LunacyPrefs.Get<int>("Test.Int"));
            Debug.LogWarning("Test.Bool: " + LunacyPrefs.Get<bool>("Test.Bool"));
            Debug.LogWarning("Test.Float: " + LunacyPrefs.Get<float>("Test.Float"));
            Debug.LogWarning("Test.String: " + LunacyPrefs.Get<string>("Test.String"));
            Debug.LogWarning("Test.Vector2: " + LunacyPrefs.Get<Vector2>("Test.Vector2"));
            Debug.LogWarning("Test.Vector3: " + LunacyPrefs.Get<Vector3>("Test.Vector3"));
            Debug.LogWarning("Test.Vector4: " + LunacyPrefs.Get<Vector4>("Test.Vector4"));
            Debug.LogWarning("Test.Vector2Int: " + LunacyPrefs.Get<Vector2Int>("Test.Vector2Int"));
            Debug.LogWarning("Test.Vector3Int: " + LunacyPrefs.Get<Vector3Int>("Test.Vector3Int"));
            Debug.LogWarning("Test.Resolution: " + LunacyPrefs.Get<Resolution>("Test.Resolution"));
            Debug.LogWarning("Test.FullScreenMode: " + LunacyPrefs.Get<FullScreenMode>("Test.FullScreenMode"));
        }
    }
}