using Lunacy.Runtime.Core.Infrastructure.Game.Services;
using Lunacy.Runtime.Core.Services.Settings.Containers;
using UnityEngine;

namespace Lunacy.Runtime.Core.Services.Settings
{
    [DisallowMultipleComponent]
    public sealed class GameSettings : MonoBehaviourService
    {
        [SerializeField] private SettingsContainer[] _containers;
        
        public SettingsContainersHolder Containers { get; private set; }
        
        public SettingsContainerGame Game => Containers.Get<SettingsContainerGame>();
        public SettingsContainerVideo Video => Containers.Get<SettingsContainerVideo>();
        public SettingsContainerAudio Audio => Containers.Get<SettingsContainerAudio>();
        public SettingsContainerNetwork Network => Containers.Get<SettingsContainerNetwork>();
        
        private void Awake()
        {
            Containers = new SettingsContainersHolder(_containers);
        }

        private void Start()
        {
            Containers.InitializeAll();
        }
    }
}