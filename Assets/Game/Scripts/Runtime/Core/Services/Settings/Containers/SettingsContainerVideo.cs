using System;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Lunacy.Runtime.Core.Services.Settings.Containers
{
    [Serializable]
    public sealed class SettingsContainerVideo : SettingsContainer
    {
        [Title("Display", Bold = true, TitleAlignment = TitleAlignments.Centered)]

#if UNITY_STANDALONE
        [field: SerializeField]
        public Setting<FullScreenMode> DisplayMode { get; private set; } = new("Video.DisplayMode", OnDisplayModeChanged);
#endif

        [field: SerializeField]
        public Setting<Vector2Int> Resolution { get; private set; } = new("Video.Resolution", OnResolutionChanged);
        
#if UNITY_STANDALONE
        [field: SerializeField]
        public Setting<bool> VSync { get; private set; } = new("Video.VSync", OnVSyncChanged);
#endif
        
        [field: SerializeField]
        public Setting<int> FPS { get; private set; } = new("Video.FPS", OnFPSChanged);
        
        [Title("Quality", Bold = true, TitleAlignment = TitleAlignments.Centered)]
        
        public override void Load()
        { 
            DisplayMode.Load();
            Resolution.Load();
            VSync.Load();
            FPS.Load();
        }
        
        public override void Save()
        {
            DisplayMode.Save();
            Resolution.Save();
            VSync.Save();
            FPS.Save();
        }
        
#if UNITY_STANDALONE
        private static void OnDisplayModeChanged(FullScreenMode value)
        {
            
        }
#endif
        
        private static void OnResolutionChanged(Vector2Int value)
        {
            
        }
        
#if UNITY_STANDALONE
        private static void OnVSyncChanged(bool value)
        {
            
        }
#endif
        
        private static void OnFPSChanged(int value)
        {
            
        }
    }
}