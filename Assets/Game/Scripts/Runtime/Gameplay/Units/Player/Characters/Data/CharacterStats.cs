using Sirenix.OdinInspector;

namespace Game.Scripts.Runtime.Gameplay.Units.Player.Characters.Data
{
    [System.Serializable]
    public class CharacterStats
    {
        [Title("Stats", Bold = true, HorizontalLine = true, TitleAlignment = TitleAlignments.Centered)]
        [ShowInInspector, ReadOnly]
        internal int Hp { get; set; }
        
        [HorizontalGroup("Def"), LabelText("Def")]
        [ShowInInspector, ReadOnly]
        internal int Def { get; set; }
        
        [HorizontalGroup("Stamina"), LabelText("Stamina")]
        [ShowInInspector, ReadOnly]
        internal int Stamina { get; set; }
        
        [HorizontalGroup("Def"), HideLabel, SuffixLabel("regen", true)]
        [ShowInInspector, ReadOnly]
        internal float DefRegen { get; set; }
        
        [HorizontalGroup("Stamina"), HideLabel, SuffixLabel("regen", true)]
        [ShowInInspector, ReadOnly]
        internal float StaminaRegen { get; set; }
        
        [HorizontalGroup("Def"), HideLabel, SuffixLabel("cd", true)]
        [ShowInInspector, ReadOnly]
        internal float DefRegenCooldown { get; set; }
        
        [HorizontalGroup("Stamina"), HideLabel, SuffixLabel("cd", true)]
        [ShowInInspector, ReadOnly]
        internal float StaminaRegenCooldown { get; set; }
        
        [Title("Cooldowns", Bold = true, HorizontalLine = true, TitleAlignment = TitleAlignments.Centered)]
        [ShowInInspector, ReadOnly, LabelText("Between Dash")]
        internal float CooldownBetweenDash { get; set; }
        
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

        internal void ApplyDamage()
        {
            
        }
    }
}