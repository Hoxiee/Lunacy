using System;
using System.Linq;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Lunacy.Runtime.Core.Services.Settings.Containers
{
    [Serializable]
    public sealed class SettingsContainerVideo : SettingsContainer
    {
#if UNITY_STANDALONE
        [field: FoldoutGroup("Display", Expanded = true)]
        [field: SerializeField]
        public Setting<FullScreenMode> DisplayMode { get; private set; } = new("Video.DisplayMode");
#endif

        [field: FoldoutGroup("Display", Expanded = true)]
        [field: SerializeField]
        public Setting<Vector2Int> Resolution { get; private set; } = new("Video.Resolution");
        
#if UNITY_STANDALONE
        [field: FoldoutGroup("Display")]
        [field: SerializeField]
        public Setting<bool> VSync { get; private set; } = new("Video.VSync");
#endif
        
        [field: FoldoutGroup("Display")]
        [field: SerializeField]
        public Setting<int> FPS { get; private set; } = new("Video.FPS");
        
        [field: FoldoutGroup("Quality", Expanded = true)]
        
        private void OnEnable()
        {
            Resolution.AddValidator(ValidateResolution);
            FPS.AddValidator(ValidateFPS);
            
            Resolution.OnValueChanged += OnResolution;
            FPS.OnValueChanged += OnFPS;
            
#if UNITY_STANDALONE
            DisplayMode.OnValueChanged += OnDisplayMode;
            VSync.OnValueChanged += OnVSync;
#endif
        }
        
        private void OnDisable()
        {
            Resolution.RemoveValidator();
            FPS.RemoveValidator();
            
            Resolution.OnValueChanged -= OnResolution;
            FPS.OnValueChanged -= OnFPS;
            
#if UNITY_STANDALONE
            DisplayMode.OnValueChanged -= OnDisplayMode;
            VSync.OnValueChanged -= OnVSync;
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
        private void OnDisplayMode(FullScreenMode value)
        {
            Screen.fullScreenMode = value;

            if (value is FullScreenMode.FullScreenWindow or FullScreenMode.ExclusiveFullScreen)
            {
                var maxResolution = Screen.resolutions.Last(r => r.refreshRate == 60);

                Resolution.SetValue(new Vector2Int(maxResolution.width, maxResolution.height));
            }
        }
#endif
        
        private void OnResolution(Vector2Int value)
        {
            Screen.SetResolution(value.x, value.y, DisplayMode.Value);
        }
        
#if UNITY_STANDALONE
        private void OnVSync(bool value)
        {
            QualitySettings.vSyncCount = value ? 1 : 0;
        }
#endif
        
        private void OnFPS(int value)
        {
            Application.targetFrameRate = value;
        }

        private bool ValidateResolution(Vector2Int value)
        {
            var res = Screen.resolutions
                .FirstOrDefault(r => r.width == value.x && r.height == value.y && r.refreshRate == 60);
            
            return res.width > 0 && res.height > 0;
        }

        private bool ValidateFPS(int value)
        {
            if (VSync.Value) return false;
            if (value == -1) return true;
            if (value % 2 != 0) return false;

            return value is > 1 and < 1001;
        }
    }
}