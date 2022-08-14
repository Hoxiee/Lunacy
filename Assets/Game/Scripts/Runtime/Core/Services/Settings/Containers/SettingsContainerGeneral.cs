using System;
using Lunacy.Runtime.Core.Utility;

namespace Lunacy.Runtime.Core.Services.Settings.Containers
{
    [Serializable]
    public sealed class SettingsContainerGeneral : ISettingsContainer
    {
        #if UNITY_STANDALONE
        public Observed<bool> DiscordRP { get; private set; }
        #endif

        public Observed<bool> FpsCounter { get; private set; }

        public SettingsContainerGeneral() 
        {
            #if UNITY_STANDALONE
            DiscordRP.OnValueChanged += OnDiscordChanged;
            #endif
            FpsCounter.OnValueChanged += OnFpsCounterChanged;
        }

        public void Load()
        {
            
        }

        public void Save()
        {
            
        }

        private void OnDiscordChanged()
        {
            
        }

        private void OnFpsCounterChanged()
        {
            
        }
    }
}