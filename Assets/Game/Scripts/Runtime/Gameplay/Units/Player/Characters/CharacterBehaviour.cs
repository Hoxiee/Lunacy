using Kato.PxAnimator;
using Lunacy.Core.Systems.PostProcessor;
using Lunacy.Core.Systems.PostProcessor.ModuleResolver;
using Lunacy.Gameplay.Units.Player.Characters.StateMachine;
using Lunacy.Gameplay.Units.Player.Characters.StateMachine.States;
using Redcode.Extensions;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

namespace Lunacy.Gameplay.Units.Player.Characters
{
    [RequireComponent(typeof(Rigidbody2D), typeof(CapsuleCollider2D))]
    public sealed class CharacterBehaviour : MonoBehaviour
    {
        #region Inspector
        
        [field: SerializeField]
        public string ID { get; private set; } = string.Empty;

        [field: SerializeField]
        public string Name { get; private set; } = string.Empty;

        [field: BoxGroup("Stats", false), LabelText("Stats")]
        [field: SerializeField]
        public CharacterBaseStats BaseStats { get; private set; } = new();

        [field: BoxGroup("Info", false), LabelText("Info")]
        [field: SerializeField]
        public CharacterStats Stats { get; private set; }

        [field: FoldoutGroup("References")]
        [field: SerializeField]
        internal PxAnimator Animator { get; private set; } = null;

        #endregion

        internal ModuleResolver<CharacterModule> ModuleResolver { get; private set; }

        internal CapsuleCollider2D Collider { get; private set; }
        internal Rigidbody2D Rigidbody { get; private set; }
        internal PlayerInput Input { get; private set; }
        internal PostProcessingWorker PostProcessing { get; private set; }

        internal CharacterDirection Direction { get; private set; } = CharacterDirection.Right;

        internal StandingState StandingState { get; private set; }
        internal WalkingState WalkingState { get; private set; }
        internal DashingState DashingState { get; private set; }

        public bool IsPlayable => Input != null;
        public bool HasDef => BaseStats.Def > 0;
        public bool HasDash => BaseStats.Dash != CharacterBaseStats.DashType.None;
        public bool IsAlive => Stats.Hp > 0;
        public bool IsDead => Stats.Hp <= 0;
        public bool CanDash => HasDash && Stats.Stamina > 0 && _cooldownBetweenDash <= 0;

        private readonly CharacterStateMachine _stateMachine = new();
        private float _cooldownBetweenDash;
        
        [Inject]
        public void Construct(PostProcessingWorker postProcessingWorker)
        {
            PostProcessing = postProcessingWorker;
        }
        
        private void Awake()
        {
            ID = ID.ToLower();
            
            if (Animator is null)
            {
                throw new UnityException("Missing reference to PxAnimator");
            }
            
            Collider = GetComponent<CapsuleCollider2D>();
            Rigidbody = GetComponent<Rigidbody2D>();
            
            Stats = new CharacterStats(BaseStats);
            ModuleResolver = new ModuleResolver<CharacterModule>();
        }

        private void Start()
        {
            if (!IsPlayable)
            {
                Animator.StartAnimation(CharacterConst.Animations.Idle);
                return;
            }
            
            ModuleResolver.FetchFromChildren(gameObject);
            
            StandingState = new StandingState(this, _stateMachine);
            WalkingState = new WalkingState(this, _stateMachine);
            DashingState = new DashingState(this, _stateMachine);
            
            _stateMachine.Init(StandingState);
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

        public void SetPlayerInput(PlayerInput input)
        {
            if (Input != null || input == null) return;
            
            Input = input;
        }

        public void Flip(CharacterDirection direction)
        {
            if (Direction == direction) return;
            
            Direction = direction;
            Animator.transform.SetLocalScaleX(Mathf.Abs(Animator.transform.localScale.x) * (float)Direction);
        }

        public enum CharacterDirection
        {
            Left = -1,
            Right = 1,
        }
    }
}