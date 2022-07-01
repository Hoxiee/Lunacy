using System;
using Game.Scripts.Runtime.Core.Extensions;
using UnityEngine;

namespace Game.Scripts.Runtime.Core.Services.Settings.Containers
{
    [Serializable]
    public sealed class SettingsContainerVideo : ISettingsContainer
    {
        #if UNITY_STANDALONE
        public Observed<FullScreenMode> DisplayMode { get; private set; }
        #endif

        public Observed<Vector2Int> Resolution { get; private set; }

        #if UNITY_STANDALONE
        public Observed<bool> VSync { get; private set; }
        #endif

        public Observed<int> FPS { get; private set; }

        public SettingsContainerVideo()
        {
            DisplayMode.OnValueChanged += OnDisplayModeChanged;
            Resolution.OnValueChanged += OnResolutionChanged;
            VSync.OnValueChanged += OnVSyncChanged;
            FPS.OnValueChanged += OnFPSChanged;
        }

        public void Load()
        {
            
        }

        public void Save()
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