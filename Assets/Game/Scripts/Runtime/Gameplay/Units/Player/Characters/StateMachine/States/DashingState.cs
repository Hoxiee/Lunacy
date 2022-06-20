using System.Collections.Generic;
using DG.Tweening;
using Lunacy.Gameplay.Game.Scripts.Runtime.Gameplay.Environment;
using Lunacy.Gameplay.Units.Player.Characters.Modules;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Lunacy.Gameplay.Units.Player.Characters.StateMachine.States
{
    public sealed class DashingState : CharacterState
    {
        private float _currentDashingTime = DefaultDashingTime;
        private Vector2 _direction;

        private readonly TrailCharacterModule _characterTrail;
        private readonly List<Collider2D> _deactivatedBarriers = new();

        private const float DefaultDashingTime = .2f;
        private const string BarrierLayerName = "FantomBarrier";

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

            if (Character.BaseStats.UsePostProcessInDash)
            {
                Character.PostProcessing.DoProcess<ChromaticAberration>(a =>
                {
                    DOTween.To(setter => a.intensity.value = setter,
                        a.intensity.value, 0.35f, DefaultDashingTime / 2).Play();
                });
            }

            if (Character.BaseStats.Dash == CharacterBaseStats.DashType.FantomDash)
            {
                DeactivateBarrierColliders();
            }

            if (Character.BaseStats.EmitTrailIf is CharacterBaseStats.TrailCondition.Always or
                CharacterBaseStats.TrailCondition.OnDash)
            {
                _characterTrail.EnableTrail();
            }
        }

        internal override void Exit()
        {
            Character.Animator.StopAnimation();

            if (Character.BaseStats.UsePostProcessInDash)
            {
                Character.PostProcessing.DoProcess<ChromaticAberration>(a =>
                {
                    DOTween.To(setter => a.intensity.value = setter,
                        a.intensity.value, 0.05f, DefaultDashingTime / 2).Play();
                });
            }

            if (Character.BaseStats.Dash == CharacterBaseStats.DashType.FantomDash)
            {
                ActivateBarrierColliders();
            }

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

        private void DeactivateBarrierColliders()
        {
            var barrierHits = Physics2D.RaycastAll(
                Character.Collider.transform.position, _direction.normalized,
                Character.BaseStats.DashLength, LayerMask.GetMask(BarrierLayerName));

            if (barrierHits.Length == 0) return;

            foreach (var hit in barrierHits)
            {
                if (hit.transform.TryGetComponent<FantomBarrier>(out var barrier))
                {
                    barrier.DeactivateBarrierForTarget(Character.Collider);
                }
                
                _deactivatedBarriers.Add(hit.collider);
            }
        }

        private void ActivateBarrierColliders()
        {
            foreach (var collider in _deactivatedBarriers)
            {
                if (collider.TryGetComponent<FantomBarrier>(out var barrier))
                {
                    barrier.ActivateBarrierForTarget(Character.Collider);
                }
            }
            
            _deactivatedBarriers.Clear();
        }
    }
}