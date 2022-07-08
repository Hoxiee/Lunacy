using System;
using System.Collections.Generic;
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
        
        internal Dictionary<State, CharacterState> States { get; private set; }
        
        internal bool HasDef => BaseStats.Def > 0;
        internal bool HasDash => BaseStats.Dash != CharacterBaseStats.DashType.None;
        internal bool IsAlive => Stats.Hp > 0;
        internal bool IsDead => Stats.Hp <= 0;
        internal bool CanDash => HasDash && Stats.Stamina > 0 && _cooldownBetweenDash <= 0;
        
        private readonly CharacterStateMachine _stateMachine = new();
        private float _cooldownBetweenDash;
        
        [SyncVar(Channel = Channel.Reliable, OnChange = nameof(OnStateChanged), ReadPermissions = ReadPermission.ExcludeOwner)]
        private State _currentState = State.Standing;
        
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
                name = $"{Name} [id={Id}]";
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
            
            name = $"{Name} [id={Id}]";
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
        
        #region Shared
        
        public void ChangeState(State state)
        {
            if (_currentState == state) return;

            _currentState = state;
            
            ChangeState();
            
            ServerRpcChangeState(_currentState);
        }
        
        public void Flip(CharacterDirection direction)
        {
            if (Direction == direction) return;

            Direction = direction;
            
            Flip();
            
            ServerRpcChangeDirection(Direction);
        }
        
        private void ChangeState()
        {
            _stateMachine.ChangeState(States[_currentState]);
        }

        private void Flip()
        {
            Container.SetLocalScaleX(Mathf.Abs(transform.localScale.x) * (float)Direction);
        }

        #endregion

        #region SyncVar OnChange

        private void OnDirectionChanged(CharacterDirection prev, CharacterDirection next, bool asServer)
        {
            if (asServer) return;
            if (prev == next) return;
            
            Debug.Log($"[SYNC VAR][ON DIRECTION CHANGED][{base.OwnerId}]: <color=orange>{next.ToString()}</color>");
            
            Flip();
        }
        
        private void OnStateChanged(State prev, State next, bool asServer)
        {
            if (asServer) return;
            if (prev == next) return;
            
            Debug.Log($"[SYNC VAR][ON STATE CHANGED][{base.OwnerId}]: <color=magenta>{next.ToString()}</color>");
            
            ChangeState();
        }

        #endregion
        
        #region RPC
        
        [Server]
        [ServerRpc]
        private void ServerRpcChangeDirection(CharacterDirection direction)
        {
            Direction = direction;
        }
        
        [Server]
        [ServerRpc]
        private void ServerRpcChangeState(State state)
        {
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
        
        private void SetupStateMachine()
        {
            States = new Dictionary<State, CharacterState>
            {
                [State.Standing]    = new StandingState(this, _stateMachine),
                [State.Walking]     = new WalkingState(this, _stateMachine),
                [State.Dashing]     = new DashingState(this, _stateMachine),
                [State.Death]       = new DeathState(this, _stateMachine),
                [State.Interaction] = new InteractionState(this, _stateMachine),
            };
            
            _stateMachine.Init(States[State.Standing]);
        }
        
        #endregion
        
        public enum CharacterDirection
        {
            Left = -1,
            Right = 1,
        }
        
        public enum State : byte
        {
            Standing,
            Walking,
            Dashing,
            Death,
            Interaction,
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