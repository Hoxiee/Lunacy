using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using FishNet.Connection;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using FishNet.Transporting;
using Game.Scripts.Runtime.Core.Systems.ModuleResolver;
using Game.Scripts.Runtime.Core.Systems.PostProcessor;
using Game.Scripts.Runtime.Gameplay.Units.Player.Characters.Data;
using Game.Scripts.Runtime.Gameplay.Units.Player.Characters.StateMachine;
using Game.Scripts.Runtime.Gameplay.Units.Player.Characters.StateMachine.States;
using Kato.PxAnimator;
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
        
        #region Properties & Fields
        
        [field: SyncVar(Channel = Channel.Reliable, OnChange = nameof(OnDirectionChanged), ReadPermissions = ReadPermission.ExcludeOwner)]
        internal CharacterDirection Direction { get; private set; } = CharacterDirection.Right;
        
        internal ModuleResolver<CharacterModule> ModuleResolver { get; private set; }
        internal PostProcessingWorker PostProcessing { get; private set; }
        internal PlayerInput Input { get; private set; }
        
        internal Dictionary<Type, CharacterState> States { get; private set; }
        
        internal bool HasDef => BaseStats.Def > 0;
        internal bool HasDash => BaseStats.Dash != DashType.None;
        internal bool IsAlive => Stats.Hp > 0;
        internal bool IsDead => Stats.Hp <= 0;
        internal bool CanDash => HasDash && Stats.Stamina > 0 && _cooldownBetweenDash <= 0;
        
        private readonly CharacterStateMachine _stateMachine = new();
        private float _cooldownBetweenDash;
        
        [SyncVar(Channel = Channel.Reliable, OnChange = nameof(OnStateChanged), ReadPermissions = ReadPermission.ExcludeOwner)]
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
            FindObjectOfType<SceneContext>().Container.InjectGameObject(gameObject);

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
                name = $"Character \"{Name}\" [id={Id}]";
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
            
            name = $"Character \"{Name}\" [id={Id}]";
        }
        
        #endregion
        
        #region Client
        
        [Client]
        private void FetchPlayerInputOnce()
        {
            if (!base.IsOwner) return;
            
            if (Input) return;
            
            Input = GetComponentInParent<PlayerUnit>().GetComponent<PlayerInput>();
            
            if (!Input)
            {
                throw new Exception("Could not fetch PlayerInput from parent");
            }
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

        private void ChangeState(Type state)
        {
            if (!States.ContainsKey(state)) return;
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
            _stateMachine.ChangeState(States[_currentState]);
        }

        #endregion
        
        #region SyncVar OnChange
        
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

            Debug.LogWarning($"prev: {prev}, next: {next}");
            
            ApplyState();
        }
        
        #endregion
        
        #region RPC
        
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
            Debug.Log(state);
            if (state?.BaseType != typeof(CharacterState)) return;
            
            _currentState = state;
        }
        
        #endregion
        
        #region Setup
        
        [Client]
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
        
        [Client]
        private void SetupStateMachine()
        {
            var states = Assembly
                .GetExecutingAssembly()
                .GetTypes()
                .Where(t => t.IsClass && !t.IsAbstract && t.IsSubclassOf(typeof(CharacterState)))
                .ToArray();
            
            States = new Dictionary<Type, CharacterState>
            {
                [typeof(StandingState)] = new StandingState(this, _stateMachine)
            };
            
            if (BaseStats.AvailableStates != StateMask.StandingOnly)
            {
                foreach (var state in states)
                {
                    if (state == typeof(StandingState)) continue;
                    
                    if (BaseStats.AvailableStates.HasFlag(Enum.Parse<StateMask>(state.Name.Replace("State", ""))))
                    {
                        States.Add(state, (CharacterState) Activator.CreateInstance(state, this, _stateMachine));
                    }
                }
            }
            
            _stateMachine.Init(States[typeof(StandingState)]);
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