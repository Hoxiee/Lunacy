using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;

namespace Game.Scripts.Runtime.Gameplay.Units.Player.Characters.Data
{
    [Serializable]
    public class CharacterStats
    {
        [HorizontalGroup("Hp"), LabelText("Hp")]
        [ShowInInspector, ReadOnly]
        internal ushort Hp { get; set; }
        
        [HorizontalGroup("Def"), LabelText("Def")]
        [ShowInInspector, ReadOnly]
        internal ushort Def { get; set; }
        
        [HorizontalGroup("Stamina"), LabelText("Stamina")]
        [ShowInInspector, ReadOnly]
        internal ushort Stamina { get; set; }

        [HorizontalGroup("Hp"), HideLabel, SuffixLabel("cd", true)]
        [ShowInInspector, ReadOnly]
        internal float HpRegen { get; set; }
        
        [HorizontalGroup("Def"), HideLabel, SuffixLabel("cd", true)]
        [ShowInInspector, ReadOnly]
        internal float DefRegen { get; set; }
        
        [HorizontalGroup("Stamina"), HideLabel, SuffixLabel("cd", true)]
        [ShowInInspector, ReadOnly]
        internal float StaminaRegen { get; set; }
        
        [Title("Cooldowns", Bold = true, HorizontalLine = true, TitleAlignment = TitleAlignments.Centered)]
        
        [ShowInInspector, ReadOnly, LabelText("Between Dash")]
        internal float CooldownBetweenDash { get; set; }

        [Title("Other", Bold = true, HorizontalLine = true, TitleAlignment = TitleAlignments.Centered)]
        
        [ShowInInspector, ReadOnly]
        internal List<string> StatusEffects { get; private set; }
        
        public CharacterStats()
        {
        }
        
        public CharacterStats(ushort hp, ushort def, ushort stamina, float hpRegen, float defRegen, float staminaRegen, float cooldownBetweenDash)
        {
            Hp = hp;
            Def = def;
            Stamina = stamina;
            HpRegen = hpRegen;
            DefRegen = defRegen;
            StaminaRegen = staminaRegen;
            CooldownBetweenDash = cooldownBetweenDash;
        }
        
        public CharacterStats(CharacterBaseStats baseStats)
        {
            Hp = baseStats.Data.Hp;
            Def = baseStats.Data.Def;
            Stamina = baseStats.Data.Stamina;
            HpRegen = baseStats.Data.HpRegen;
            DefRegen = baseStats.Data.DefRegen;
            StaminaRegen = baseStats.Data.StaminaRegen;
            CooldownBetweenDash = 0;
        }
        
        internal void ApplyDamage(ushort count)
        {
            
        }
        
        internal void UseStamina(ushort count)
        {
            
        }

        internal void AddStatusEffect()
        {
            
        }

        internal void RemoveStatusEffect()
        {
            
        }
    }
}