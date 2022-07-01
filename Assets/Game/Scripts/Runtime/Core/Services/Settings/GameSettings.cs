using Game.Scripts.Runtime.Core.Infrastructure.Game.Services;
using Game.Scripts.Runtime.Core.Services.Settings.Containers;
using UnityEngine;

namespace Game.Scripts.Runtime.Core.Services.Settings
{
    public sealed class GameSettings : MonoBehaviourService
    {
        public static GameSettings Instance { get; private set; }

        #if UNITY_EDITOR
        [SerializeField] private bool loadFromPlayerPrefs = true;
        #endif

        public SettingsContainerGeneral General { get; private set; } = new();
        public SettingsContainerVideo Video { get; private set; } = new();
        public SettingsContainerSounds Sounds { get; private set; } = new();
        public SettingsContainerOnline Online { get; private set; } = new();

        private void Awake()
        {
            Init();

            Instance = this;
        }

        private void Init()
        {
            #if UNITY_EDITOR
                if (loadFromPlayerPrefs) Load();
                else Save();
            #else
                Load();
            #endif
        }

        private void Load()
        {
            General.Load();
            Video.Load();
            Sounds.Load();
            Online.Load();
        }

        private void Save()
        {
            General.Save();
            Video.Save();
            Sounds.Save();
            Online.Save();
        }

        public static class PlayerPrefsUtils
        {
            
        }
    }
}