using System;
using FishNet.Object;
using Game.Scripts.Runtime.Core.Systems.ModuleResolver;
using Game.Scripts.Runtime.Core.Systems.PostProcessor;
using Game.Scripts.Runtime.Gameplay.Units.Player.Characters.Data;
using Game.Scripts.Runtime.Gameplay.Units.Player.Characters.StateMachine;
using Game.Scripts.Runtime.Gameplay.Units.Player.Characters.StateMachine.States;
using Kato.PxAnimator;
using Lunacy.Gameplay.Units.Player.Characters;
using Redcode.Extensions;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

namespace Game.Scripts.Runtime.Gameplay.Units.Player.Characters
{
    public sealed class CharacterBehaviour : NetworkBehaviour
    {
        #region Serialized

        [field: SerializeField]
        public string Id { get; private set; } = string.Empty;

        [field: SerializeField]
        public string Name { get; private set; } = string.Empty;

        [field: SerializeField]
        public bool Playable { get; private set; } = true;

        [field: BoxGroup("Stats", false), LabelText("Stats")]
        [field: SerializeField]
        public CharacterBaseStats BaseStats { get; private set; } = new();

        [field: BoxGroup("Info", false), LabelText("Info")]
        [field: SerializeField]
        public CharacterStats Stats { get; private set; }

        [field: FoldoutGroup("References"), Required]
        [field: SerializeField]
        internal Transform Container { get; private set; } = null;

        [field: FoldoutGroup("References"), Required]
        [field: SerializeField]
        internal PxAnimator Animator { get; private set; } = null;

        [field: FoldoutGroup("References"), Required]
        [field: SerializeField]
        internal Collider2D Collider { get; private set; } = null;

        [field: FoldoutGroup("References"), Required]
        [field: SerializeField]
        internal Rigidbody2D Rigidbody { get; private set; } = null;
        
        #endregion
        
        #region Properites

        internal ModuleResolver<CharacterModule> ModuleResolver { get; private set; }
        internal PostProcessingWorker PostProcessing { get; private set; }
        internal PlayerInput Input { get; private set; }

        internal CharacterDirection Direction { get; private set; } = CharacterDirection.Right;

        internal StandingState StandingState { get; private set; }
        internal WalkingState WalkingState { get; private set; }
        internal DashingState DashingState { get; private set; }

        #endregion

        #region Getter Properties

        public bool HasDef => BaseStats.Def > 0;
        public bool HasDash => BaseStats.Dash != CharacterBaseStats.DashType.None;
        public bool IsAlive => Stats.Hp > 0;
        public bool IsDead => Stats.Hp <= 0;
        public bool CanDash => HasDash && Stats.Stamina > 0 && _cooldownBetweenDash <= 0;

        #endregion

        private bool _constructed = false;

        private readonly CharacterStateMachine _stateMachine = new();
        private PlayerInput _input;
        private float _cooldownBetweenDash;

        [Inject]
        public void Construct(PostProcessingWorker postProcessingWorker)
        {
            PostProcessing = postProcessingWorker;

            _constructed = true;
        }
        
        #region Unity

        private void Awake()
        {
            Id = Id.ToLower();

            if (Animator is null)
            {
                throw new UnityException("Missing reference to PxAnimator");
            }

            Stats = new CharacterStats(BaseStats);
            ModuleResolver = new ModuleResolver<CharacterModule>();
        }

        private void OnDestroy()
        {
            _stateMachine.ExitState();
        }

        private void Update()
        {
            _stateMachine.CurrentState?.Update();
        }

        private void FixedUpdate()
        {
            _stateMachine.CurrentState?.FixedUpdate();
        }

        private void LateUpdate()
        {
            _stateMachine.CurrentState?.LateUpdate();
        }

        #endregion

        public override void OnStartClient()
        {
            base.OnStartClient();

            if (!_constructed)
            {
                FindObjectOfType<SceneContext>().Container.InjectGameObject(gameObject);

                Initialize();
                
                if (!_constructed) return;
            }
        }

        public void Flip(CharacterDirection direction)
        {
            if (Direction == direction) return;
            
            Direction = direction;
            Container.SetLocalScaleX(Mathf.Abs(transform.localScale.x) * (float)Direction);
        }

        private void Initialize()
        {
            if (!base.IsOwner)
            {
                Animator.StartAnimation(CharacterConst.Animations.Idle);

                return;
            }

            FetchAndSetPlayerInputOnce();

            ModuleResolver.FetchFromChildren(gameObject);

            StandingState = new StandingState(this, _stateMachine);
            WalkingState = new WalkingState(this, _stateMachine);
            DashingState = new DashingState(this, _stateMachine);

            _stateMachine.Init(StandingState);
        }

        private void FetchAndSetPlayerInputOnce()
        {
            if (Input) return;

            Input = GetComponentInParent<PlayerInput>();

            if (!Input)
            {
                throw new Exception("Could not fetch PlayerInput from parent");
            }
        }

        public enum CharacterDirection
        {
            Left = -1,
            Right = 1,
        }
    }
}