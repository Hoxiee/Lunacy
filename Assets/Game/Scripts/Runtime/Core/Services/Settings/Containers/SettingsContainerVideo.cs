using System;
using System.Linq;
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
        public Setting<FullScreenMode> DisplayMode { get; private set; } = new("Video.DisplayMode");
#endif

        [field: SerializeField]
        public Setting<Vector2Int> Resolution { get; private set; } = new("Video.Resolution");
        
#if UNITY_STANDALONE
        [field: SerializeField]
        public Setting<bool> VSync { get; private set; } = new("Video.VSync");
#endif
        
        [field: SerializeField]
        public Setting<int> FPS { get; private set; } = new("Video.FPS");
        
        [Title("Quality", Bold = true, TitleAlignment = TitleAlignments.Centered)]
        
        private void OnEnable()
        {
            Resolution.AddValidator(ValidateResolutionChanging);
            FPS.AddValidator(ValidateFPSChanging);
            
            Resolution.OnValueChanged += OnResolutionChanged;
            FPS.OnValueChanged += OnFPSChanged;
            
#if UNITY_STANDALONE
            DisplayMode.OnValueChanged += OnDisplayModeChanged;
            VSync.OnValueChanged += OnVSyncChanged;
#endif
        }
        
        private void OnDisable()
        {
            Resolution.RemoveValidator();
            FPS.RemoveValidator();
            
            Resolution.OnValueChanged -= OnResolutionChanged;
            FPS.OnValueChanged -= OnFPSChanged;
            
#if UNITY_STANDALONE
            DisplayMode.OnValueChanged -= OnDisplayModeChanged;
            VSync.OnValueChanged -= OnVSyncChanged;
#endif
        }

        public override void Load()
        { 
            Resolution.Load();
            FPS.Load();
            
#if UNITY_STANDALONE
            DisplayMode.Load();
            VSync.Load();
#endif
        }
        
        public override void Save()
        {
            Resolution.Save();
            FPS.Save();
            
#if UNITY_STANDALONE
            DisplayMode.Save();
            VSync.Save();
#endif
        }
        
#if UNITY_STANDALONE
        private void OnDisplayModeChanged(FullScreenMode value)
        {
            Screen.fullScreenMode = value;

            if (value is FullScreenMode.FullScreenWindow or FullScreenMode.ExclusiveFullScreen)
            {
                var maxResolution = Screen.resolutions.Last(r => r.refreshRate == 60);

                Resolution.SetValue(new Vector2Int(maxResolution.width, maxResolution.height));
            }
        }
#endif
        
        private void OnResolutionChanged(Vector2Int value)
        {
            Screen.SetResolution(value.x, value.y, DisplayMode.Value);
        }
        
#if UNITY_STANDALONE
        private void OnVSyncChanged(bool value)
        {
            QualitySettings.vSyncCount = value ? 1 : 0;
        }
#endif
        
        private void OnFPSChanged(int value)
        {
            Application.targetFrameRate = value;
        }

        private bool ValidateResolutionChanging(Vector2Int value)
        {
            var res = Screen.resolutions
                .FirstOrDefault(r => r.width == value.x && r.height == value.y && r.refreshRate == 60);
            
            return res.width > 0 && res.height > 0;
        }

        private bool ValidateFPSChanging(int value)
        {
            if (VSync.Value) return false;
            if (value == -1) return true;
            if (value % 2 != 0) return false;

            return value is > 1 and < 1001;
        }
    }
}