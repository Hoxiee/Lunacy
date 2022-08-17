using Sirenix.OdinInspector;
using UnityEngine;

namespace Lunacy.Runtime.Core.Services.Settings.Containers
{
    public sealed class SettingsContainerGame : SettingsContainer
    {
        [Title("General", Bold = true, TitleAlignment = TitleAlignments.Centered)]
        [field: SerializeField]
        public Setting<bool> FpsCounter { get; private set; } = new("Game.FpsCounter");

        public override void Load()
        {
            FpsCounter.Load();
        }

        public override void Save()
        {
            FpsCounter.Save();
        }
    }
}