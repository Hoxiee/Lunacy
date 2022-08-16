using Sirenix.OdinInspector;
using UnityEngine;

namespace Lunacy.Runtime.Core.Services.Settings.Containers
{
    public sealed class SettingsContainerGame : SettingsContainer
    {
        [Title("General", Bold = true, TitleAlignment = TitleAlignments.Centered)]
        [field: SerializeField]
        public Setting<bool> FpsCounter { get; private set; } = new(OnFpsCounterChanged);
        
        public override void Load()
        {
            
        }

        public override void Save()
        {
            
        }

        private static void OnFpsCounterChanged(bool value)
        {
            
        }
    }
}