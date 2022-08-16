using Lunacy.Runtime.Core.Infrastructure.Game.Services;
using Lunacy.Runtime.Core.Services.Settings.Containers;
using UnityEngine;

namespace Lunacy.Runtime.Core.Services.Settings
{
    [DisallowMultipleComponent]
    public sealed class GameSettings : MonoBehaviourService
    {
        #if UNITY_EDITOR
        [SerializeField] private bool loadFromPlayerPrefs = true;
        #endif
        
        public SettingsContainersHolder Containers { get; private set; }

        public SettingsContainerGame Game => Containers.Get<SettingsContainerGame>();
        public SettingsContainerVideo Video => Containers.Get<SettingsContainerVideo>();
        public SettingsContainerAudio Audio => Containers.Get<SettingsContainerAudio>();
        public SettingsContainerNetwork Network => Containers.Get<SettingsContainerNetwork>();
        
        private void Awake()
        {
            Containers = new SettingsContainersHolder(GetComponentsInChildren<SettingsContainer>(true));

            #if UNITY_EDITOR
            {
                if (loadFromPlayerPrefs)
                {
                    Containers.LoadAll();
                }
                else
                {
                    Containers.SaveAll();
                }
            }
            #else
            {
                Containers.LoadAll();
            }
            #endif
        }
    }
}