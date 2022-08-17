using Lunacy.Runtime.Core.Infrastructure.Game.Services;
using Lunacy.Runtime.Core.Services.Settings.Containers;
using UnityEngine;

namespace Lunacy.Runtime.Core.Services.Settings
{
    [DisallowMultipleComponent]
    public sealed class GameSettings : MonoBehaviourService
    {
        #if UNITY_EDITOR
        [SerializeField] private bool loadSaved = true;
        [Space]
        #endif

        [SerializeField] private SettingsContainer[] _containers;

        public SettingsContainersHolder Containers { get; private set; }

        public SettingsContainerGame Game => Containers.Get<SettingsContainerGame>();
        public SettingsContainerVideo Video => Containers.Get<SettingsContainerVideo>();
        public SettingsContainerAudio Audio => Containers.Get<SettingsContainerAudio>();
        public SettingsContainerNetwork Network => Containers.Get<SettingsContainerNetwork>();
        
        private void Awake()
        {
            Containers = new SettingsContainersHolder(_containers);

            #if UNITY_EDITOR
            {
                if (loadSaved)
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