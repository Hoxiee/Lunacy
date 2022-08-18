// using System;
// using System.Linq;
// using Lunacy.Runtime.Core.Infrastructure.Game.Services;
// using Sirenix.OdinInspector;
// using UnityEngine;
//
// namespace Lunacy.Runtime.Core
// {
//     [DisallowMultipleComponent]
//     public sealed class GameSettings : MonoBehaviourService
//     {
//         public static GameSettings Instance { get; private set; }
//         
//         #region Serialized
//
//         #if UNITY_EDITOR
//         [SerializeField]
//         private bool loadFromPlayerPrefs = true;
//         #endif
//
//         #if UNITY_STANDALONE
//         [FoldoutGroup("GENERAL")]
//         [SerializeField]
//         private bool _discordRP = true;
//         #endif
//         
//         [FoldoutGroup("GENERAL")]
//         [SerializeField]
//         private bool _fpsCounter;
//
//         #if UNITY_STANDALONE
//         [FoldoutGroup("GRAPHICS")]
//         [SerializeField]
//         private FullScreenMode _displayMode = FullScreenMode.FullScreenWindow;
//         
//         [FoldoutGroup("GRAPHICS")]
//         [SerializeField]
//         private Vector2Int _resolution;
//         
//         [FoldoutGroup("GRAPHICS")]
//         [SerializeField]
//         private bool _vsync;
//         #else
//         [FoldoutGroup("GRAPHICS")]
//         [ShowInInpector, ReadOnly]
//         private Vector2Int _resolution;
//         #endif
//         
//         [FoldoutGroup("GRAPHICS")]
//         [SerializeField]
//         private short _fps = 60;
//
//         #endregion
//
//         #region Properties
//
//         #region - GENERAL
//         #if UNITY_STANDALONE
//         public bool DiscordRP => _discordRP;
//         #endif
//         public bool FPSCounter => _fpsCounter;
//         #endregion
//
//         #region - GRAPHICS
//         #if UNITY_STANDALONE
//         public FullScreenMode DisplayMode => _displayMode;
//         #endif
//         public Vector2Int Resolution => _resolution;
//         #if UNITY_STANDALONE
//         public bool VSync => _vsync;
//         #endif
//         public short FPS => _fps;
//         #endregion
//
//         #endregion
//
//         #region Actions
//
//         #region - GENERAL
//         #if UNITY_STANDALONE
//         public event Action<bool> DiscordRPUpdated;
//         #endif
//         public event Action<bool> FPSCounterUpdated;
//         #endregion
//
//         #region - GRAPHICS
//         #if UNITY_STANDALONE
//         public event Action<FullScreenMode> DisplayModeUpdated;
//         public event Action<Vector2Int> ResolutionUpdated;
//         public event Action<bool> VSyncUpdated;
//         #endif
//         public event Action<int> FPSUpdated;
//         #endregion
//
//         #endregion
//
//         #region Unity
//         
// #if UNITY_EDITOR
//         public void Awake()
//         {
//             if (loadFromPlayerPrefs) 
//                 LoadSettings();
//             else 
//                 SaveSettings();
//
//             InitSettings();
//             
//             Instance = this;
//         }
// #endif
//         
// #if !UNITY_EDITOR
//         public void Awake()
//         {
//             LoadSettings();
//             
//             InitSettings();
//
//             Instance = this;
//         }
// #endif
//         
//         #endregion
//
//         private void InitSettings()
//         {
//             #if UNITY_STANDALONE
//             _displayMode = Screen.fullScreenMode;
//             _resolution = new Vector2Int(Screen.currentResolution.width, Screen.currentResolution.height);
//             #endif
//         }
//
//         private void LoadSettings()
//         {
//             #if UNITY_STANDALONE
//             SetDiscordRP(PlayerPrefs.GetInt("Settings.DiscordRP", DiscordRP ? 1 : 0) == 1);
//             #endif
//             SetFPSCounter(PlayerPrefs.GetInt("Settings.FpsCounter", FPSCounter ? 1 : 0) == 1);
//                 
//             #if UNITY_STANDALONE
//             SetVSync(PlayerPrefs.GetInt("Settings.VSync", VSync ? 1 : 0) == 1);
//             #endif
//             SetFPS((short) PlayerPrefs.GetInt("Settings.FPS", FPS));
//         }
//
//         private void SaveSettings()
//         {
//             PlayerPrefs.SetInt("Settings.DiscordRP", DiscordRP ? 1 : 0);
//             PlayerPrefs.SetInt("Settings.FpsCounter", FPSCounter ? 1 : 0);
//             PlayerPrefs.SetInt("Settings.VSync", VSync ? 1 : 0);
//             PlayerPrefs.SetInt("Settings.FPS", FPS);
//         }
//
//         #region Updating settings methods
//
//         #region - GENERAL
//         #if UNITY_STANDALONE
//         /// <summary>
//         /// Setting up Discord Rich Presence
//         /// </summary>
//         /// <remarks>Available only for UNITY_STANDALONE.</remarks>
//         /// <param name="value"></param>
//         public void SetDiscordRP(bool value)
//         {
//             _discordRP = value;
//             PlayerPrefs.SetInt("Settings.DiscordRP", value ? 1 : 0);
//             DiscordRPUpdated?.Invoke(value);
//         }
//         #endif
//         
//         /// <summary>
//         /// Setting up FPS counter on the game screen
//         /// </summary>
//         /// <param name="value"></param>
//         public void SetFPSCounter(bool value)
//         {
//             _fpsCounter = value;
//             PlayerPrefs.SetInt("Settings.FpsCounter", value ? 1 : 0);
//             FPSCounterUpdated?.Invoke(value);
//         }
//         #endregion
//
//         #region - GRAPHICS
//         #if UNITY_STANDALONE
//         /// <summary>
//         /// Setting up the game display mode (FullScreenMode)
//         /// </summary>
//         /// <remarks>Available only for UNITY_STANDALONE.</remarks>
//         /// <param name="screenMode">Windows, MaximizeWindow, FullScreenWindow, ExclusiveFullScreen</param>
//         public void SetDisplayMode(FullScreenMode screenMode)
//         {
//             _displayMode = screenMode;
//             Screen.fullScreenMode = screenMode;
//             
//             if (screenMode is FullScreenMode.FullScreenWindow or FullScreenMode.ExclusiveFullScreen)
//             {
//                 var maxResolution = Screen.resolutions.Last(r => r.refreshRate == 60);
//
//                 Screen.SetResolution(maxResolution.width, maxResolution.height, DisplayMode);
//                 ResolutionUpdated?.Invoke(new Vector2Int(maxResolution.width, maxResolution.height));
//             }
//             
//             DisplayModeUpdated?.Invoke(screenMode);
//         }
//
//         public void SetResolution(int width, int height)
//         {
//             SetResolution(new Vector2Int(width, height));
//         }
//         
//         /// <summary>
//         /// Setting the resolution of the game window from the available resolutions for the current screen
//         /// </summary>
//         /// <remarks>Available only for UNITY_STANDALONE.</remarks>
//         /// <param name="resolution">Resolution in Vector2(width, height)</param>
//         public void SetResolution(Vector2Int resolution)
//         {
//             var res = Screen.resolutions
//                 .FirstOrDefault(r => r.width == resolution.x && r.height == resolution.y && r.refreshRate == 60);
//             
//             if (res.width <= 0 || res.height <= 0) return;
//             
//             Screen.SetResolution(res.width, res.height, DisplayMode);
//             ResolutionUpdated?.Invoke(resolution);
//             
//             // foreach (var res in Screen.resolutions)
//             // {
//             //     if (res.width == (int) resolution.x && res.height == (int) resolution.y)
//             //     {
//             //         Screen.SetResolution(res.width, res.height, DisplayMode);
//             //         ResolutionUpdated?.Invoke(resolution);
//             //         return;
//             //     }
//             // }
//         }
//         
//         /// <summary>
//         /// Setting the vertical synchronisation.
//         /// </summary>
//         /// <remarks>Available only for UNITY_STANDALONE.</remarks>
//         /// <param name="value"></param>
//         public void SetVSync(bool value)
//         {
//             _vsync = value;
//             QualitySettings.vSyncCount = VSync ? 1 : 0;
//             PlayerPrefs.SetInt("Settings.VSync", value ? 1 : 0);
//             VSyncUpdated?.Invoke(value);
//         }
//         #endif
//
//         /// <summary>
//         /// Setting the application's target framerate. Framerate must be a multiple of 2
//         /// </summary>
//         /// <param name="target"></param>
//         public void SetFPS(short target)
//         {
//             if (target != -1)
//             {
//                 if (target % 2 != 0) return;
//                 if (target is <= 1 or >= 1001) return;
//             }
//
//             _fps = target;
//             Application.targetFrameRate = target;
//             PlayerPrefs.SetInt("Settings.FPS", target);
//             FPSUpdated?.Invoke(target);
//         }
//         #endregion
//
//         #endregion
//
//         #region Editor
//
// #if UNITY_EDITOR && UNITY_STANDALONE
//         private void OnValidate()
//         {
//             if (_displayMode is FullScreenMode.FullScreenWindow or FullScreenMode.ExclusiveFullScreen)
//             {
//                 _resolution = new Vector2Int(Screen.currentResolution.width, Screen.currentResolution.height);
//             }
//         }
// #endif
//         
//         #endregion
//     }
// }