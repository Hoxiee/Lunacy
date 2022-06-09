using Kato.PxAnimator;
using Lunacy.Gameplay.Units.Player.Characters.States;
using Mirror;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

namespace Lunacy.Gameplay.Units.Player.Characters
{
    [RequireComponent(typeof(Rigidbody2D), typeof(CapsuleCollider2D))]
    public sealed class CharacterBehaviour : NetworkBehaviour
    {
        [field: SerializeField]
        public string ID { get; private set; } = string.Empty;

        [field: SerializeField]
        public string Name { get; private set; } = string.Empty;

        [field: BoxGroup("Stats", false), LabelText("Stats")]
        [field: SerializeField]
        public CharacterBaseStats BaseStats { get; private set; }

        [field: BoxGroup("Info", false), LabelText("Info")]
        [field: SerializeField]
        public CharacterStats Stats { get; private set; } = new();

        [field: FoldoutGroup("References")]
        [field: SerializeField]
        internal PxAnimator Animator { get; private set; }

        internal CapsuleCollider2D Collider { get; private set; }
        internal Rigidbody2D Rigidbody { get; private set; }
        internal PlayerInput Input { get; private set; }

        #region States

        internal StandingState StandingState { get; private set; }
        internal WalkingState WalkingState { get; private set; }

        #endregion

        private readonly StateMachine _stateMachine = new();

        private void Awake()
        {
            ID = ID.ToLower();
            
            if (Animator is null)
            {
                throw new UnityException("Missing reference to PxAnimator");
            }

            Collider = GetComponent<CapsuleCollider2D>();
            Rigidbody = GetComponent<Rigidbody2D>();
        }

        private void Start()
        {
            if (Input == null)
            {
                Animator.StartAnimation(CharacterConst.IdleAnimation);
                return;
            }

            StandingState = new StandingState(this, _stateMachine);
            WalkingState = new WalkingState(this, _stateMachine);

            _stateMachine.Init(StandingState);
        }

        private void OnDestroy()
        {
            _stateMachine.Destroy();
        }

        private void Update()
        {
            _stateMachine.CurrentState?.Update();
        }

        private void FixedUpdate()
        {
            _stateMachine.CurrentState?.FixedUpdate();
        }

        private void AddPlayerInput(PlayerInput input)
        {
            if (Input != null || input == null) return;
            
            Input = input;
        }

        // ReSharper disable once ClassNeverInstantiated.Global
        public sealed class Factory
        {
            private readonly DiContainer _diContainer;
            private readonly PlayerInput _input;

            public Factory(DiContainer diContainer, PlayerInput input = null)
            {
                _diContainer = diContainer;
                _input = input;
            }

            public CharacterBehaviour Create(CharacterBehaviour character, Transform parent)
            {
                var characterObject = _diContainer
                    .InstantiatePrefabForComponent<CharacterBehaviour>(character, parent);
                
                characterObject.AddPlayerInput(_input);
            
                return characterObject;
            }

            public CharacterBehaviour Create(CharacterBehaviour character, Transform transform, Transform parent)
            {
                var characterObject = _diContainer
                    .InstantiatePrefabForComponent<CharacterBehaviour>(
                        character, transform.position, transform.rotation, parent);
                
                characterObject.AddPlayerInput(_input);

                return characterObject;
            }
        }
    }
}