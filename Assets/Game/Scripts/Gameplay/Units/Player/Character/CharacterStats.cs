using Sirenix.OdinInspector;
using UnityEngine;

namespace Game.Scripts.Gameplay.Units.Player.Character
{
    [System.Serializable]
    public struct CharacterStats
    {
        [field: SerializeField, ReadOnly]
        internal int Hp { get; private set; }

        [field: HorizontalGroup("Def"), LabelText("Def")]
        [field: SerializeField, ReadOnly]
        internal int Def { get; private set; }

        [field: HorizontalGroup("Stamina"), LabelText("Stamina")]
        [field: SerializeField, ReadOnly]
        internal int Stamina { get; private set; }

        [field: HorizontalGroup("Def"), HideLabel, SuffixLabel("regen", true)]
        [field: SerializeField, ReadOnly]
        internal float DefRegen { get; private set; }

        [field: HorizontalGroup("Stamina"), HideLabel, SuffixLabel("regen", true)]
        [field: SerializeField, ReadOnly]
        internal float StaminaRegen { get; private set; }

        [field: HorizontalGroup("Def"), HideLabel, SuffixLabel("cooldown", true)]
        [field: SerializeField, ReadOnly]
        internal float DefRegenCooldown { get; private set; }

        [field: HorizontalGroup("Stamina"), HideLabel, SuffixLabel("cooldown", true)]
        [field: SerializeField, ReadOnly]
        internal float StaminaRegenCooldown { get; private set; }
    }
}