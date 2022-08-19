using Sirenix.OdinInspector;
using UnityEngine;

namespace Lunacy.Runtime.Core.Services.Settings.Containers
{
    public sealed class SettingsContainerGame : SettingsContainer
    {
        #region Settings
        
        [field: FoldoutGroup("General", Expanded = true)]
        [field: SerializeField]
        public Setting<bool> FpsCounter { get; private set; } = new("Game.FpsCounter");
        
        #endregion
        
        #region Unity
        
        

        #endregion
        
        #region Events
        
        
        
        #endregion
        
        #region Validators
        
        
        
        #endregion
    }
}