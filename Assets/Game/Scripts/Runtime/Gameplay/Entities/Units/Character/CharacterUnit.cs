using System;
using FishNet.Connection;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using Lunacy.Runtime.Core.Extensions;
using Lunacy.Runtime.Core.Systems.ModuleResolver;
using Lunacy.Runtime.Core.Systems.PostProcessor;
using Lunacy.Runtime.Core.Systems.PxAnimator;
using Lunacy.Runtime.Gameplay.Entities.Units.Character.Data;
using Lunacy.Runtime.Gameplay.Entities.Units.Character.StateMachine;
using Lunacy.Runtime.Gameplay.Entities.Units.Character.StateMachine.States;
using Lunacy.Runtime.Gameplay.Entities.Units.Player;
using Redcode.Extensions;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

namespace Lunacy.Runtime.Gameplay.Entities.Units.Character
{
    public sealed class CharacterUnit : Unit
    {
        #region Serialized
        
        [field: BoxGroup("General")]
        [field: SerializeField]
        public string Id { get; private set; } = string.Empty;
        
        [field: BoxGroup("General")]
        [field: SerializeField]
        public string Name { get; private set; } = string.Empty;
        
        [field: BoxGroup("Stats", false), LabelText("Stats")]
        [field: SerializeField]
        public CharacterBaseStats BaseStats { get; private set; } = new();
        
        [field: BoxGroup("Info", false), LabelText("Info")]
        [field: SyncVar(OnChange = nameof(OnStatsChanged), ReadPermissions = ReadPermission.ExcludeOwner)]
        [field: ShowInInspector, ReadOnly, HideInEditorMode]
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
        
        #region Properties & Fields
        
        [field: SyncVar(OnChange = nameof(OnDirectionChanged), ReadPermissions = ReadPermission.ExcludeOwner)]
        internal CharacterDirection Direction { get; private set; } = CharacterDirection.Right;
        
        internal ModuleResolver<CharacterModule> ModuleResolver { get; private set; }
        internal PostProcessingWorker PostProcessing { get; private set; }
        internal PlayerInput Input { get; private set; }
        
        internal bool HasDef => BaseStats.Data.Def > 0;
        internal bool HasDash => BaseStats.Movement.Dash.Type != DashType.None;
        internal bool IsAlive => Stats.Hp > 0;
        internal bool IsDead => Stats.Hp <= 0;
        internal bool CanDash => HasDash && Stats.Stamina > 0 && Stats.DashCooldown <= 0;
        
        private readonly CharacterStateMachine _stateMachine = new();
        
        [SyncVar(OnChange = nameof(OnStateChanged), ReadPermissions = ReadPermission.ExcludeOwner)]
        private Type _currentState = typeof(StandingState);
        
        #endregion
        
        #region Injectors
        
        [Inject]
        public void Construct(PostProcessingWorker postProcessingWorker)
        {
            PostProcessing = postProcessingWorker;
        }
        
        #endregion
        
        #region Unity Callbacks
        
        private void Awake()
        {
            this.SelfInject();
            
            Id = Id.ToLower();

            if (!Animator)
            {
                throw new UnityException("Missing reference to PxAnimator");
            }
            
            ModuleResolver = new ModuleResolver<CharacterModule>();
            
            ModuleResolver.FetchFromChildren(gameObject);
        }

        private void OnDestroy()
        {
            _stateMachine.Dispose();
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
        
        #region Network Callbacks
        
        [Server]
        public override void OnSpawnServer(NetworkConnection connection)
        {
            base.OnSpawnServer(connection);
            
            if (base.IsServerOnly)
            {
                name = $"Character [owner={connection.ClientId.ToString()}, {Id}:{Name}]";
            }
        }
        
        [Client]
        public override void OnStartClient()
        {
            base.OnStartClient();
            
            if (base.IsOwner)
            {
                SetupWithOwner();
            }
            else
            {
                SetupWithoutOwner();
            }
            
            name = $"Character [{Id}:{Name}]";
        }
        
        #endregion
        
        #region Public API
        
        public void ChangeState<TState>() where TState : CharacterState
        {
            ChangeState(typeof(TState));
        }
        
        public void Flip(CharacterDirection direction)
        {
            if (Direction == direction) return;

            Direction = direction;

            ApplyFlip();
            Server_ChangeDirection(Direction);
        }
        
        #endregion
        
        #region Private API
        
        [Client(RequireOwnership = true)]
        private void FetchPlayerInputOnce()
        {
            if (Input) return;
            
            var player = GetComponentInParent<PlayerUnit>();
            if (player)
            {
                Input = player.GetComponent<PlayerInput>();
            }
        }
        
        [Client(RequireOwnership = true)]
        private void ChangeState(Type state)
        {
            if (!_stateMachine.States.ContainsKey(state)) return;
            if (_currentState == state) return;
            
            _currentState = state;
            
            ApplyState();
            Server_ChangeState(_currentState);
        }
        
        private void ApplyFlip()
        {
            Container.SetLocalScaleX(Mathf.Abs(transform.localScale.x) * (float)Direction);
        }
        
        private void ApplyState()
        {
            _stateMachine.ChangeState(_currentState);
        }
        
        #endregion
        
        #region RPC

        [Server]
        [ServerRpc]
        private void Server_UpdateStats(CharacterStats stats)
        {
            Stats = stats;
        }
        
        [Server]
        [ServerRpc]
        private void Server_ChangeDirection(CharacterDirection direction)
        {
            Direction = direction;
        }
        
        [Server]
        [ServerRpc]
        private void Server_ChangeState(Type state)
        {
            if (state?.BaseType != typeof(CharacterState)) return;
            
            _currentState = state;
        }
        
        #endregion
        
        #region SyncVar OnChange

        private void OnStatsChanged(CharacterStats prev, CharacterStats next, bool asServer)
        {
            if (asServer) return;
            
            
        }

        private void OnDirectionChanged(CharacterDirection prev, CharacterDirection next, bool asServer)
        {
            if (asServer) return;
            if (prev == next) return;
            
            ApplyFlip();
        }

        private void OnStateChanged(Type prev, Type next, bool asServer)
        {
            if (asServer) return;
            if (prev == next) return;
            
            ApplyState();
        }

        #endregion
        
        #region Setup
        
        [Client(RequireOwnership = true)]
        private void SetupWithOwner()
        {
            Stats = new CharacterStats(BaseStats);

            FetchPlayerInputOnce();

            SetupStateMachine();
        }
        
        private void SetupWithoutOwner()
        {
            SetupStateMachine();
        }
        
        private void SetupStateMachine()
        {
            _stateMachine.Init(this, BaseStats.Data.AvailableStates);
        }
        
        #endregion
        
        public enum CharacterDirection : sbyte
        {
            Left = -1,
            Right = 1,
        }
    }
}

// ⠄⠄⠄⢰⣧⣼⣯⠄⣸⣠⣶⣶⣦⣾⠄⠄⠄⠄⡀⠄⢀⣿⣿⠄⠄⠄⢸⡇⠄⠄ \\
// ⠄⠄⠄⣾⣿⠿⠿⠶⠿⢿⣿⣿⣿⣿⣦⣤⣄⢀⡅⢠⣾⣛⡉⠄⠄⠄⠸⢀⣿⠄ \\
// ⠄⠄⢀⡋⣡⣴⣶⣶⡀⠄⠄⠙⢿⣿⣿⣿⣿⣿⣴⣿⣿⣿⢃⣤⣄⣀⣥⣿⣿⠄ \\
// ⠄⠄⢸⣇⠻⣿⣿⣿⣧⣀⢀⣠⡌⢻⣿⣿⣿⣿⣿⣿⣿⣿⣿⠿⠿⠿⣿⣿⣿⠄ \\
// ⠄⢀⢸⣿⣷⣤⣤⣤⣬⣙⣛⢿⣿⣿⣿⣿⣿⣿⡿⣿⣿⡍⠄⠄⢀⣤⣄⠉⠋⣰ \\
// ⠄⣼⣖⣿⣿⣿⣿⣿⣿⣿⣿⣿⢿⣿⣿⣿⣿⣿⢇⣿⣿⡷⠶⠶⢿⣿⣿⠇⢀⣤ \\
// ⠘⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣽⣿⣿⣿⡇⣿⣿⣿⣿⣿⣿⣷⣶⣥⣴⣿⡗ \\
// ⢀⠈⢿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⡟⠄ \\
// ⢸⣿⣦⣌⣛⣻⣿⣿⣧⠙⠛⠛⡭⠅⠒⠦⠭⣭⡻⣿⣿⣿⣿⣿⣿⣿⣿⡿⠃⠄ \\
// ⠘⣿⣿⣿⣿⣿⣿⣿⣿⡆⠄⠄⠄⠄⠄⠄⠄⠄⠹⠈⢋⣽⣿⣿⣿⣿⣵⣾⠃⠄ \\
// ⠄⠘⣿⣿⣿⣿⣿⣿⣿⣿⠄⣴⣿⣶⣄⠄⣴⣶⠄⢀⣾⣿⣿⣿⣿⣿⣿⠃⠄⠄ \\
// ⠄⠄⠈⠻⣿⣿⣿⣿⣿⣿⡄⢻⣿⣿⣿⠄⣿⣿⡀⣾⣿⣿⣿⣿⣛⠛⠁⠄⠄⠄ \\
// ⠄⠄⠄⠄⠈⠛⢿⣿⣿⣿⠁⠞⢿⣿⣿⡄⢿⣿⡇⣸⣿⣿⠿⠛⠁⠄⠄⠄⠄⠄ \\
// ⠄⠄⠄⠄⠄⠄⠄⠉⠻⣿⣿⣾⣦⡙⠻⣷⣾⣿⠃⠿⠋⠁⠄⠄⠄⠄⠄⢀⣠⣴ \\
// ⣿⣿⣿⣶⣶⣮⣥⣒⠲⢮⣝⡿⣿⣿⡆⣿⡿⠃⠄⠄⠄⠄⠄⠄⠄⣠⣴⣿⣿⣿ \\