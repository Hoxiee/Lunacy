using System;
using System.Collections.Generic;
using DG.Tweening;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Game.Scripts.Runtime.Gameplay.Units.Player.Characters.Data
{
    [Serializable]
    public class CharacterBaseStats
    {
        #region Foldout Group -> DATA

        [field: Title("General")]
        [field: FoldoutGroup("Data")]
        [field: SerializeField, Range(1, 100)]
        public int Hp { get; private set; }

        [field: FoldoutGroup("Data")]
        [field: SerializeField, Range(0, 100)]
        public int Def { get; private set; }

        [field: FoldoutGroup("Data")]
        [field: SerializeField, Range(0, 100)]
        public int Stamina { get; private set; }

        [field: Title("Timers")]
        [field: FoldoutGroup("Data"), ShowIf("@Def > 0")]
        [field: SerializeField, Range(0, 100)]
        public float DefRegen { get; private set; }

        [field: FoldoutGroup("Data"), ShowIf("@Stamina > 0")]
        [field: SerializeField, Range(0, 100)]
        public float StaminaRegen { get; private set; }

        #endregion

        #region Foldout Group -> MOVEMENT

        [field: FoldoutGroup("Movement")]
        [field: SerializeField, Range(0.1f, 100)]
        public float Speed { get; private set; }

        [field: FoldoutGroup("Movement"), PropertySpace]
        [field: SerializeField]
        public DashType Dash { get; private set; }

        [field: FoldoutGroup("Movement"), ShowIf("@Dash != DashType.None")]
        [field: SerializeField, Range(0.1f, 10), LabelText("Duration")]
        public float DashDuration { get; private set; } = 0.2f;
        
        [field: FoldoutGroup("Movement"), ShowIf("@Dash != DashType.None")]
        [field: SerializeField, Range(1, 30), LabelText("Length")]
        public float DashLength { get; private set; }
        
        [field: FoldoutGroup("Movement"), ShowIf("@Dash != DashType.None")]
        [field: SerializeField, LabelText("Ease")]
        public Ease DashEase { get; private set; }
        
        [field: FoldoutGroup("Movement"), ShowIf("@Dash != DashType.None")]
        [field: SerializeField, Range(0.1f, 100), LabelText("Cooldown")]
        public float DashCooldown { get; private set; }
        
        #endregion

        #region Foldout Group -> OBTAINING

        [field: FoldoutGroup("Obtaining")]
        [field: SerializeField]
        public ObtainingType Obtaining { get; private set; }

        [field: Title("Data")]
        [field: FoldoutGroup("Obtaining"), ShowIf("@Obtaining == ObtainingType.Recruitment")]
        [field: SerializeField, Range(1, 10000)]
        public int Cost { get; private set; }

        [field: Title("Data")]
        [field: FoldoutGroup("Obtaining"), ShowIf("@Obtaining == ObtainingType.Salvation")]
        [field: SerializeField, Range(0.001f, 1)]
        public float Chance { get; private set; }

        [field: Title("Data")]
        [field: FoldoutGroup("Obtaining"), ShowIf("@Obtaining == ObtainingType.Summon")]
        [field: SerializeField]
        public List<ObtainingMaterial> Materials { get; private set; }

        #endregion

        #region Foldout Group -> VISUAL
        
        [field: SerializeField]
        public CharacterVisual Visual { get; private set; }
        
        #endregion

        [Serializable]
        public struct ObtainingMaterial
        {
            [field: SerializeField] public string Id { get; private set; }
            [field: SerializeField, Range(1, 100)] public int Count { get; private set; }
        }
        
        [Serializable]
        public struct CharacterVisual
        {
            [field: SerializeField]
            public TrailCondition EmitTrailIf { get; private set; }
        
            [field: SerializeField]
            public bool UsePostProcessingInDash { get; private set; }

            [field: SerializeField, ShowIf("UsePostProcessingInDash")]
            public AnimationCurve DashPostProcessingCurve { get; private set; }
        }

        public enum DashType
        {
            None,
            Dash,
            FantomDash
        }

        public enum ObtainingType
        {
            None,
            FreeForStart,
            Recruitment,
            Salvation,
            Summon
        }

        public enum TrailCondition
        {
            None,
            Always,
            OnWalk,
            OnDash
        }
    }
}