using Sirenix.OdinInspector;
using UnityEngine;

namespace Lunacy.Runtime.Core.Services.Settings.Containers
{
    public sealed class SettingsContainerNetwork : SettingsContainer
    {
        #region Settings
        
        // [field: FoldoutGroup("General", Expanded = true)]
        
#if UNITY_STANDALONE
        [field: FoldoutGroup("Integrations", Expanded = true)]
        [field: Tooltip("Only for Standalone platforms")]
        [field: SerializeField]
        public Setting<bool> DiscordRP { get; private set; } = new("Network.DiscordRP");
#endif
        
        #endregion

        #region Unity
        
        

        #endregion
        
        #region Events
        
        
        
        #endregion
        
        #region Validators
        
        
        
        #endregion
    }
}