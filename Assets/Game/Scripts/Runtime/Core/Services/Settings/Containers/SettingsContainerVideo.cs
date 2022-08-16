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
        public Setting<FullScreenMode> DisplayMode { get; private set; }
        #endif

        [field: SerializeField]
        public Setting<Vector2Int> Resolution { get; private set; }

        #if UNITY_STANDALONE
        [field: SerializeField]
        public Setting<bool> VSync { get; private set; }
        #endif

        [field: SerializeField]
        public Setting<int> FPS { get; private set; }
        
        [Title("Quality", Bold = true, TitleAlignment = TitleAlignments.Centered)]

        public override void Load()
        {
            
        }

        public override void Save()
        {
            
        }

        private void OnDisplayModeChanged()
        {
            
        }

        private void OnResolutionChanged()
        {
            
        }

        private void OnVSyncChanged()
        {
            
        }

        private void OnFPSChanged()
        {
            
        }
    }
}