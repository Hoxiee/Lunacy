using Sirenix.OdinInspector;
using UnityEngine;

namespace Lunacy.Runtime.Core.Services.Settings.Containers
{
    public sealed class SettingsContainerNetwork : SettingsContainer
    {
        // [field: FoldoutGroup("General", Expanded = true)]
        
#if UNITY_STANDALONE
        [field: FoldoutGroup("Integrations", Expanded = true)]
        [field: SerializeField]
        public Setting<bool> DiscordRP { get; private set; } = new("Network.DiscordRP");
#endif
        
        public override void Load()
        {
            DiscordRP.Load();
        }
        
        public override void Save()
        {
            DiscordRP.Save();
        }
    }
}