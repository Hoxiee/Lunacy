using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Game.Scripts.Gameplay.Units.Player.Character
{
    public sealed class CharacterBehaviour : MonoBehaviour
    {
        #region Properies
        
        [field: SerializeField]
        public string Name { get; private set; } = string.Empty;

        #region Foldout Group -> Data

        [field: Title("General")]
        [field: FoldoutGroup("DATA")]
        [field: SerializeField, Range(1, 100)]
        public int Hp { get; private set; } = 5;

        [field: FoldoutGroup("DATA")]
        [field: SerializeField, Range(1, 100)]
        public int Def { get; private set; } = 5;

        [field: FoldoutGroup("DATA")]
        [field: SerializeField, Range(1, 100)]
        public int Stamina { get; private set; } = 5;

        [field: Title("Timers")]
        [field: FoldoutGroup("DATA")]
        [field: SerializeField, Range(0, 100)]
        public float HpRegen { get; private set; } = 0;

        [field: FoldoutGroup("DATA")]
        [field: SerializeField, Range(0, 100)]
        public float DefRegen { get; private set; } = 5;

        [field: FoldoutGroup("DATA")]
        [field: SerializeField, Range(0, 100)]
        public float StaminaRegen { get; private set; } = 2;

        #endregion

        #region Foldout Group -> MOVEMENT

        [field: FoldoutGroup("MOVEMENT")]
        [field: SerializeField, Range(0.1f, 100)]
        public float Speed { get; private set; } = 1f;

        [field: FoldoutGroup("MOVEMENT"), PropertySpace]
        [field: SerializeField]
        public DashType Dash { get; private set; } = DashType.None;

        [field: FoldoutGroup("MOVEMENT"), ShowIf("@Dash == DashType.Dash")]
        [field: SerializeField, LabelText("Length")]
        public float DashLength { get; private set; } = 6;
        
        [field: FoldoutGroup("MOVEMENT"), ShowIf("@Dash == DashType.Dash")]
        [field: SerializeField, LabelText("Cooldown")]
        public float DashCooldown { get; private set; } = 0.5f;
        
        [field: FoldoutGroup("MOVEMENT"), ShowIf("@Dash == DashType.Dash")]
        [field: SerializeField, LabelText("Regen")]
        public float DashRegen { get; private set; } = 0;

        #endregion

        #region Foldout Group -> OBTAINING

        [field: FoldoutGroup("OBTAINING")]
        [field: SerializeField]
        public ObtainingType Obtaining { get; private set; } = ObtainingType.None;

        [field: Title("Recruitment Data")]
        [field: FoldoutGroup("OBTAINING"), ShowIf("@Obtaining == ObtainingType.Recruitment")]
        [field: SerializeField]
        public int Cost { get; private set; } = 10;

        [field: Title("Salvation Data")]
        [field: FoldoutGroup("OBTAINING"), ShowIf("@Obtaining == ObtainingType.Salvation")]
        [field: SerializeField]
        public ObtainingRare Rare { get; private set; } = ObtainingRare.Common;

        [field: FoldoutGroup("OBTAINING"), ShowIf("@Obtaining == ObtainingType.Salvation")]
        [field: SerializeField]
        public float Chance { get; private set; } = 0.5f;

        [field: Title("Summon Data")]
        [field: FoldoutGroup("OBTAINING"), ShowIf("@Obtaining == ObtainingType.Summon")]
        [field: SerializeField]
        public List<ObtainingMaterial> Materials { get; private set; } = new();

        #endregion

        #endregion

        [System.Serializable]
        public struct ObtainingMaterial
        {
            [field: SerializeField] public string Id { get; private set; }
            [field: SerializeField] public int Count { get; private set; }
        }
        
        public enum DashType
        {
            None,
            Dash
        }

        public enum ObtainingRare
        {
            Common,
            Rare,
            Legendary
        }

        public enum ObtainingType
        {
            None,
            FreeForStart,
            Recruitment,
            Salvation,
            Summon
        }
    }
}