using System;
using System.Linq;
using Kato.Components.Singleton;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Lunacy.Core
{
    [DisallowMultipleComponent]
    public sealed class GameSettings : UnitySingleton<GameSettings>
    {
        #region Serialized fields

        #if UNITY_EDITOR
        [SerializeField]
        private bool loadFromPlayerPrefs = true;
        #endif

        #if UNITY_STANDALONE
        [FoldoutGroup("GENERAL")]
        [SerializeField]
        private bool _discordRP = true;
        #endif
        
        [FoldoutGroup("GENERAL")]
        [SerializeField]
        private bool _fpsCounter;

        #if UNITY_STANDALONE
        [FoldoutGroup("GRAPHICS")]
        [SerializeField]
        private FullScreenMode _displayMode = FullScreenMode.FullScreenWindow;
        
        [FoldoutGroup("GRAPHICS")]
        [SerializeField]
        private Vector2Int _resolution;
        
        [FoldoutGroup("GRAPHICS")]
        [SerializeField]
        private bool _vsync;
        #else
        [FoldoutGroup("GRAPHICS")]
        [ShowInInpector, ReadOnly]
        private Vector2 _resolution;
        #endif
        
        [FoldoutGroup("GRAPHICS")]
        [SerializeField]
        private int _fps = 60;

        #endregion

        #region Properties

        #region - GENERAL
        #if UNITY_STANDALONE
        public static bool DiscordRP => Instance._discordRP;
        #endif
        public static bool FPSCounter => Instance._fpsCounter;
        #endregion

        #region - GRAPHICS
        #if UNITY_STANDALONE
        public static FullScreenMode DisplayMode => Instance._displayMode;
        #endif
        public static Vector2Int Resolution => Instance._resolution;
        #if UNITY_STANDALONE
        public static bool VSync => Instance._vsync;
        #endif
        public static int FPS => Instance._fps;
        #endregion

        #endregion

        #region Actions

        #region - GENERAL
        #if UNITY_STANDALONE
        public static event Action<bool> DiscordRPUpdated;
        #endif
        public static event Action<bool> FPSCounterUpdated;
        #endregion

        #region - GRAPHICS
        #if UNITY_STANDALONE
        public static event Action<FullScreenMode> DisplayModeUpdated;
        public static event Action<Vector2> ResolutionUpdated;
        public static event Action<bool> VSyncUpdated;
        #endif
        public static event Action<int> FPSUpdated;
        #endregion

        #endregion

        #region MonoBehaviour

        private void Start()
        {
            #if UNITY_EDITOR
            if (loadFromPlayerPrefs)
            {
                LoadSettings();
            }
            else
            {
                SaveSettings();
            }
            #else
            LoadSettings();
            #endif

            InitSettings();
        }

        #endregion

        private static void InitSettings()
        {
            #if UNITY_STANDALONE
            Instance._displayMode = Screen.fullScreenMode;
            Instance._resolution = new Vector2Int(Screen.currentResolution.width, Screen.currentResolution.height);
            #endif
        }

        private static void LoadSettings()
        {
            #if UNITY_STANDALONE
            SetDiscordRP(PlayerPrefs.GetInt("settings.discordRP", DiscordRP ? 1 : 0) == 1);
            #endif
            SetFPSCounter(PlayerPrefs.GetInt("settings.fpsCounter", FPSCounter ? 1 : 0) == 1);
                
            #if UNITY_STANDALONE
            SetVSync(PlayerPrefs.GetInt("settings.vsync", VSync ? 1 : 0) == 1);
            #endif
            SetFPS(PlayerPrefs.GetInt("settings.fps", FPS));
        }

        private static void SaveSettings()
        {
            PlayerPrefs.SetInt("settings.discordRP", DiscordRP ? 1 : 0);
            PlayerPrefs.SetInt("settings.fpsCounter", FPSCounter ? 1 : 0);
            PlayerPrefs.SetInt("settings.vsync", VSync ? 1 : 0);
            PlayerPrefs.SetInt("settings.fps", FPS);
        }

        #region Updating settings methods

        #region - GENERAL
        #if UNITY_STANDALONE
        /// <summary>
        /// Setting up Discord Rich Presence
        /// </summary>
        /// <remarks>Available only for UNITY_STANDALONE.</remarks>
        /// <param name="enabled"></param>
        public static void SetDiscordRP(bool enabled)
        {
            Instance._discordRP = enabled;
            PlayerPrefs.SetInt("settings.discordRP", enabled ? 1 : 0);
            DiscordRPUpdated?.Invoke(enabled);
        }
        #endif
        
        /// <summary>
        /// Setting up FPS counter on the game screen
        /// </summary>
        /// <param name="enabled"></param>
        public static void SetFPSCounter(bool enabled)
        {
            Instance._fpsCounter = enabled;
            PlayerPrefs.SetInt("settings.fpsCounter", enabled ? 1 : 0);
            FPSCounterUpdated?.Invoke(enabled);
        }
        #endregion

        #region - GRAPHICS
        #if UNITY_STANDALONE
        /// <summary>
        /// Setting up the game display mode (FullScreenMode)
        /// </summary>
        /// <remarks>Available only for UNITY_STANDALONE.</remarks>
        /// <param name="screenMode">Windows, MaximizeWindow, FullScreenWindow, ExclusiveFullScreen</param>
        public static void SetDisplayMode(FullScreenMode screenMode)
        {
            Instance._displayMode = screenMode;
            Screen.fullScreenMode = screenMode;

            if (screenMode is FullScreenMode.FullScreenWindow or FullScreenMode.ExclusiveFullScreen)
            {
                var maxResolution = Screen.resolutions.Last();
                SetResolution(new Vector2(maxResolution.width, maxResolution.height));
            }
            
            DisplayModeUpdated?.Invoke(screenMode);
        }

        /// <summary>
        /// Setting the resolution of the game window from the available resolutions for the current screen
        /// </summary>
        /// <remarks>Available only for UNITY_STANDALONE.</remarks>
        /// <param name="resolution">Resolution in Vector2(width, height)</param>
        public static void SetResolution(Vector2 resolution)
        {
            foreach (var res in Screen.resolutions)
            {
                if (res.width != (int) resolution.x || res.height != (int) resolution.y) continue;

                Screen.SetResolution(res.width, res.height, DisplayMode);
                ResolutionUpdated?.Invoke(resolution);
                return;
            }
        }
        
        /// <summary>
        /// Setting the vertical synchronisation.
        /// </summary>
        /// <remarks>Available only for UNITY_STANDALONE.</remarks>
        /// <param name="enabled"></param>
        public static void SetVSync(bool enabled)
        {
            Instance._vsync = enabled;
            QualitySettings.vSyncCount = VSync ? 1 : 0;
            PlayerPrefs.SetInt("settings.vsync", enabled ? 1 : 0);
            VSyncUpdated?.Invoke(enabled);
        }
        #endif

        /// <summary>
        /// Setting the application's target framerate. Framerate must be a multiple of 2
        /// </summary>
        /// <param name="target"></param>
        public static void SetFPS(int target)
        {
            if (target % 2 != 0) return;
            if (target is <= 1 or >= 1001) return;
            
            Instance._fps = target;
            Application.targetFrameRate = target;
            PlayerPrefs.SetInt("settings.fps", target);
            FPSUpdated?.Invoke(target);
        }
        #endregion

        #endregion

        #region Editor

#if UNITY_EDITOR && UNITY_STANDALONE
        private void OnValidate()
        {
            if (_displayMode is FullScreenMode.FullScreenWindow or FullScreenMode.ExclusiveFullScreen)
            {
                _resolution = new Vector2Int(Screen.currentResolution.width, Screen.currentResolution.height);
            }
        }
#endif
        
        #endregion
    }
}