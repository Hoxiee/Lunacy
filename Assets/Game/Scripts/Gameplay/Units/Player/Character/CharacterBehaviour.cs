using Game.Scripts.Gameplay.Units.Player.Character.States;
using Kato.PxAnimator;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

namespace Game.Scripts.Gameplay.Units.Player.Character
{
    [RequireComponent(typeof(Rigidbody2D), typeof(CapsuleCollider2D))]
    public sealed class CharacterBehaviour : MonoBehaviour
    {
        [field: SerializeField]
        public string Name { get; private set; } = string.Empty;

        [field: SerializeField, BoxGroup("Stats", false)]
        public CharacterBaseStats BaseStats { get; private set; } = new();

        [field: SerializeField, BoxGroup("Info", false), LabelText("Info")]
        public CharacterStats Stats { get; private set; } = new();

        internal PxAnimator Animator { get; private set; }
        internal CapsuleCollider2D Collider { get; private set; }
        internal Rigidbody2D Rigidbody { get; private set; }
        internal PlayerInput Input { get; private set; }
        
        internal StandingState StandingState { get; private set; }
        internal WalkingState WalkingState { get; private set; }

        private readonly StateMachine _stateMachine = new();

        private void Awake()
        {
            Collider = GetComponent<CapsuleCollider2D>();
            Rigidbody = GetComponent<Rigidbody2D>();
        }

        private void Start()
        {
            StandingState = new StandingState(this, _stateMachine);
            WalkingState = new WalkingState(this, _stateMachine);
            
            _stateMachine.Init(StandingState);
        }

        private void OnDestroy()
        {
            _stateMachine.Destroy();
        }

        [Inject]
        public void Construct(PlayerInput playerInput)
        {
            Input = playerInput;
        }
    }
}