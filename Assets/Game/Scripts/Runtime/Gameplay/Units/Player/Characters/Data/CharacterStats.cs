using Game.Scripts.Runtime.Gameplay.Units.Player.Characters.Data;
using Sirenix.OdinInspector;

namespace Lunacy.Gameplay.Units.Player.Characters
{
    [System.Serializable]
    public class CharacterStats
    {
        [ShowInInspector, ReadOnly]
        internal int Hp { get; private set; }

        [HorizontalGroup("Def"), LabelText("Def")]
        [ShowInInspector, ReadOnly]
        internal int Def { get; private set; }

        [HorizontalGroup("Stamina"), LabelText("Stamina")]
        [ShowInInspector, ReadOnly]
        internal int Stamina { get; private set; }

        [HorizontalGroup("Def"), HideLabel, SuffixLabel("regen", true)]
        [ShowInInspector, ReadOnly]
        internal float DefRegen { get; private set; }

        [HorizontalGroup("Stamina"), HideLabel, SuffixLabel("regen", true)]
        [ShowInInspector, ReadOnly]
        internal float StaminaRegen { get; private set; }

        [HorizontalGroup("Def"), HideLabel, SuffixLabel("cd", true)]
        [ShowInInspector, ReadOnly]
        internal float DefRegenCooldown { get; private set; }

        [HorizontalGroup("Stamina"), HideLabel, SuffixLabel("cd", true)]
        [ShowInInspector, ReadOnly]
        internal float StaminaRegenCooldown { get; private set; }

        public CharacterStats()
        {
        }
        
        public CharacterStats(CharacterBaseStats baseStats)
        {
            Hp = baseStats.Hp;
            Def = baseStats.Def;
            Stamina = baseStats.Stamina;
            DefRegen = baseStats.DefRegen;
            StaminaRegen = baseStats.StaminaRegen;
            DefRegenCooldown = baseStats.DefRegen;
            StaminaRegenCooldown = baseStats.StaminaRegen;
        }
    }
}