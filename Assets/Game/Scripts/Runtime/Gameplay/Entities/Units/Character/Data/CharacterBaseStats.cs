using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using Lunacy.Runtime.Gameplay.Entities.Units.Character.StateMachine;
using Lunacy.Runtime.Gameplay.Weapons;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Lunacy.Runtime.Gameplay.Entities.Units.Character.Data
{
    [Serializable]
    public class CharacterBaseStats
    {
        #region Serialized

        [field: SerializeField, BoxGroup("__Dat", false)] public StatsData Data { get; private set; } = new();
        [field: SerializeField, BoxGroup("__Atk", false)] public StatsAttack Attack { get; private set; } = new();
        [field: SerializeField, BoxGroup("__Mov", false)] public StatsMovement Movement { get; private set; } = new();
        [field: SerializeField, BoxGroup("__Obt", false)] public StatsObtaining Obtaining { get; private set; } = new();
        [field: SerializeField, BoxGroup("__Vis", false)] public StatsVisual Visual { get; private set; } = new();
        
        #endregion
        
        [Serializable]
        public class StatsData
        {
            [field: SerializeField]
            public CharacterStateMachine.StateMask AvailableStates { get; private set; }
            
            [field: TitleGroup("General", BoldTitle = true, HorizontalLine = true, Alignment = TitleAlignments.Centered)]
            [field: SerializeField, Range(1, 200)]
            public ushort Hp { get; private set; }
            
            [field: TitleGroup("General")]
            [field: SerializeField, Range(0, 200)]
            public ushort Def { get; private set; }
            
            [field: TitleGroup("General")]
            [field: SerializeField, Range(0, 200)]
            public ushort Stamina { get; private set; }
            
            [field: TitleGroup("Regens", BoldTitle = true, HorizontalLine = true, Alignment = TitleAlignments.Centered)]
            [field: Tooltip("Not regen if 0"), ShowIf("@Def > 0")]
            [field: SerializeField, Range(0, 120)]
            public float DefRegen { get; private set; }
            
            [field: TitleGroup("Regens")]
            [field: Tooltip("Not regen if 0"), ShowIf("@Stamina > 0")]
            [field: SerializeField, Range(0, 120)]
            public float StaminaRegen { get; private set; }
            
            [field: TitleGroup("Regens")]
            [field: Tooltip("Not regen if 0"), ShowIf("@Hp > 0")]
            [field: SerializeField, Range(0, 300)]
            public float HpRegen { get; private set; }
        }

        [Serializable]
        public class StatsAttack
        {
            #if UNITY_EDITOR
            [field: ValueDropdown(nameof(Editor_GetAllWeaponIds), ExcludeExistingValuesInList = true)]
            #endif
            [field: SerializeField, PropertySpace]
            public string WeaponId { get; private set; }

            [field: SerializeField, Range(0, 999)]
            public float DamageModifier { get; private set; }
            
            [field: BoxGroup("_SCrit", false)]
            [field: SerializeField]
            public StatsCritical Critical { get; private set; } = new();
            
            [Serializable]
            public class StatsCritical
            {
                [field: SerializeField, Range(0f, 10f)]
                public float Modifier { get; private set; }
                
                [field: SerializeField, Range(0f, 1f)]
                public float Chance { get; private set; }
            }
            
            #if UNITY_EDITOR
            private IEnumerable Editor_GetAllWeaponIds()
            {
                var guids = UnityEditor.AssetDatabase.FindAssets("t:WeaponHolder");

                if (guids.Length == 0) return null;

                var path = UnityEditor.AssetDatabase.GUIDToAssetPath(guids[0]);
                var weapons = UnityEditor.AssetDatabase.LoadAssetAtPath<WeaponHolder>(path).AllWeapons;
                
                if (!weapons.Select(w => w.Id).Contains(WeaponId))
                {
                    WeaponId = string.Empty;
                }
                
                if (weapons.Count == 0) return null;

                var values = new ValueDropdownList<string>();
                values.AddRange(weapons.Select(w => new ValueDropdownItem<string>(
                    $"{w.Id} ({w.GetType().Name.Replace("Weapon", "")})", 
                    w.Id)));

                return values;
            }
            #endif
        }

        [Serializable]
        public class StatsMovement
        {
            [field: SerializeField, Range(0.1f, 30)]
            public float Speed { get; private set; }
            
            [field: BoxGroup("_SDash", false)]
            [field: SerializeField]
            public StatsDash Dash { get; private set; } = new();
            
            [Serializable]
            public class StatsDash
            {
                [field: SerializeField]
                public DashType Type { get; private set; }

                [field: TitleGroup("Dash Config", BoldTitle = true, HorizontalLine = true, Alignment = TitleAlignments.Centered)]
                [field: HideIf("@Type == DashType.None")]
                [field: SerializeField]
                public bool Fantom { get; private set; }
                
                [field: TitleGroup("Dash Config")]
                [field: HideIf("@Type == DashType.None")]
                [field: SerializeField, Range(0.1f, 10)]
                public float Duration { get; private set; } = 0.2f;
                
                [field: TitleGroup("Dash Config")]
                [field: HideIf("@Type == DashType.None")]
                [field: SerializeField, Range(1, 30)]
                public float Length { get; private set; }
                
                [field: TitleGroup("Dash Config")]
                [field: HideIf("@Type == DashType.None || Type == DashType.Blink")]
                [field: SerializeField]
                public Ease Ease { get; private set; }
                
                [field: TitleGroup("Dash Config")]
                [field: HideIf("@Type == DashType.None")]
                [field: SerializeField, Range(0.1f, 120)]
                public float Cooldown { get; private set; }
            }
        }

        [Serializable]
        public class StatsObtaining
        {
            [field: SerializeField]
            public ObtainingType Type { get; private set; }
            
            [field: TitleGroup("Obtaining Config", BoldTitle = true, HorizontalLine = true, Alignment = TitleAlignments.Centered)]
            [field: ShowIf("@Type == ObtainingType.Recruitment")]
            [field: SerializeField, Range(1, 9999)]
            public short Cost { get; private set; }
            
            [field: TitleGroup("Obtaining Config")]
            [field: ShowIf("@Type == ObtainingType.Salvation")]
            [field: SerializeField, Range(0.001f, 1f)]
            public float Chance { get; private set; }
            
            [field: TitleGroup("Obtaining Config")]
            [field: ShowIf("@Type == ObtainingType.Summon")]
            [field: SerializeField]
            public List<ObtainingMaterial> Materials { get; private set; }
            
            [Serializable]
            public struct ObtainingMaterial
            {
                [field: SerializeField]
                public string Id { get; private set; }
                
                [field: SerializeField, Range(1, 99)]
                public int Count { get; private set; }
            }
        }
        
        [Serializable]
        public class StatsVisual
        {
            [field: SerializeField]
            public TrailCondition EmitTrailIf { get; private set; }
        
            [field: SerializeField]
            public bool UsePostProcessEffects { get; private set; }

            [field: SerializeField, ShowIf(nameof(UsePostProcessEffects))]
            public AnimationCurve DashPostProcessingCurve { get; private set; }
        }
    }
}