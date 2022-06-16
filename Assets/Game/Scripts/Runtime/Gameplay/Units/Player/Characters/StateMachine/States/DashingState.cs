using System.Collections.Generic;
using Lunacy.Gameplay.Units.Player.Characters.Modules;
using UnityEngine;

namespace Lunacy.Gameplay.Units.Player.Characters.StateMachine.States
{
    public sealed class DashingState : CharacterState
    {
        private float _currentDashingTime = DefaultDashingTime;
        private Vector2 _direction;

        private readonly TrailCharacterModule _characterTrail;
        private readonly int _barrierLayerMask = LayerMask.GetMask("FantomBarrier");
        private readonly List<Collider2D> _ignoringShadowBarriers = new();

        private const float DefaultDashingTime = .2f;

        public DashingState(CharacterBehaviour character, CharacterStateMachine stateMachine) : base(character, stateMachine)
        {
            _characterTrail = Character.ModuleResolver.Resolve<TrailCharacterModule>();
        }

        internal override void Enter()
        {
            Character.Animator.StartAnimation(CharacterConst.Animations.Dash);

            _direction = Character.Rigidbody.velocity.normalized.magnitude > 0
                ? Character.Rigidbody.velocity.normalized
                : new Vector2((int)Character.Direction, 0);
            _direction *= Character.BaseStats.DashLength;

            if (Character.BaseStats.Dash == CharacterBaseStats.DashType.FantomDash) StartingToIgnoreBarrierColliders();

            if (Character.BaseStats.EmitTrailIf is CharacterBaseStats.TrailCondition.Always or
                CharacterBaseStats.TrailCondition.OnDash)
            {
                _characterTrail.EnableTrail();
            }
        }

        internal override void Exit()
        {
            Character.Animator.StopAnimation();

            if (Character.BaseStats.Dash == CharacterBaseStats.DashType.FantomDash) EndingToIgnoreBarrierColliders();

            if (Character.BaseStats.EmitTrailIf is CharacterBaseStats.TrailCondition.Always or 
                CharacterBaseStats.TrailCondition.OnDash)
            {
                _characterTrail.DisableTrail();
            }
        }

        internal override void FixedUpdate()
        {
            Character.Rigidbody.MovePosition(Character.Rigidbody.position + _direction * _currentDashingTime);

            if ((_currentDashingTime -= Time.fixedDeltaTime) > 0) return;

            _currentDashingTime = DefaultDashingTime;
            Character.Rigidbody.velocity = Vector2.zero;

            StateMachine.ChangeState(
                Character.Input.actions[CharacterConst.InputActions.Walk].ReadValue<Vector2>().magnitude > 0
                    ? Character.WalkingState
                    : Character.StandingState);
        }

        private void StartingToIgnoreBarrierColliders()
        {
            var barrierHits = Physics2D.RaycastAll(
                Character.Collider.transform.position,
                _direction.normalized,
                Character.BaseStats.DashLength,
                _barrierLayerMask);

            if (barrierHits.Length == 0) return;

            foreach (var hit in barrierHits)
            {
                _ignoringShadowBarriers.Add(hit.collider);
                Physics2D.IgnoreCollision(Character.Collider, hit.collider, true);
            }
        }

        private void EndingToIgnoreBarrierColliders()
        {
            foreach (var barrier in _ignoringShadowBarriers)
            {
                Physics2D.IgnoreCollision(Character.Collider, barrier, false);
            }
            
            _ignoringShadowBarriers.Clear();
        }
    }
}