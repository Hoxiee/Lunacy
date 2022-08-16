using Sirenix.OdinInspector;
using UnityEngine;

namespace Lunacy.Runtime.Core.Services.Settings.Containers
{
    public sealed class SettingsContainerNetwork : SettingsContainer
    {
        [Title("General", Bold = true, TitleAlignment = TitleAlignments.Centered)]
        
#if UNITY_STANDALONE
        [Title("Integrations", Bold = true, TitleAlignment = TitleAlignments.Centered)]
        [field: SerializeField]
        public Setting<bool> DiscordRP { get; private set; } = new("Network.DiscordRP", OnDiscordRPChanged);
#endif

        public override void Load()
        {
            DiscordRP.Load();
        }

        public override void Save()
        {
            DiscordRP.Save();
        }

#if UNITY_STANDALONE
        private static void OnDiscordRPChanged(bool value)
        {
            Debug.LogWarning($"DISCORD CHANGED TO <b>{value.ToString()}</b>");
        }
#endif
    }
}