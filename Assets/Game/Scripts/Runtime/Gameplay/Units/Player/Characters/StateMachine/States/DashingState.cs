using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Game.Scripts.Runtime.Gameplay.Environment;
using Game.Scripts.Runtime.Gameplay.Units.Player.Characters.Data;
using Game.Scripts.Runtime.Gameplay.Units.Player.Characters.Modules;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Game.Scripts.Runtime.Gameplay.Units.Player.Characters.StateMachine.States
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

            if (Character.IsOwner)
            {
                CalculateDirection();
            
                RunPostProcessingEffectsIfEnabled();
                DeactivateBarriersIfEnabled();
                StartTrailIfEnabled();
            }
            else
            {
                DeactivateBarriersIfEnabled();
                StartTrailIfEnabled();
            }
            
            UniTask.Void(ProcessDash);
        }
        
        internal override void Exit()
        {
            Character.Animator.StopAnimation();
            
            if (Character.IsOwner)
            {
                ActivateBarriersIfEnabled();
                StopTrailIfEnabled();
            }
            else
            {
                ActivateBarriersIfEnabled();
                StopTrailIfEnabled();
            }
        }
        
        private async UniTaskVoid ProcessDash()
        {
            while (_currentDashingTime > 0)
            {
                _currentDashingTime -= Time.fixedDeltaTime;
                
                Character.Rigidbody.MovePosition(Character.Rigidbody.position + _direction * _currentDashingTime);
                
                await UniTask.Yield(PlayerLoopTiming.FixedUpdate);
            }
            
            if (Character.IsOwner)
            {
                _currentDashingTime = DefaultDashingTime;
                Character.Rigidbody.velocity = Vector2.zero;
                
                Character.ChangeState(
                    Character.Input.actions[CharacterConst.InputActions.Walk].ReadValue<Vector2>().magnitude > 0
                        ? CharacterBehaviour.State.Walking
                        : CharacterBehaviour.State.Standing);
            }
        }
        
        #region Enter/Exit Methods
        
        private void CalculateDirection()
        {
            _direction = Character.Rigidbody.velocity.normalized.magnitude > 0
                ? Character.Rigidbody.velocity.normalized
                : new Vector2((int)Character.Direction, 0);
            _direction *= Character.BaseStats.DashLength;
        }
        
        private void RunPostProcessingEffectsIfEnabled()
        {
            if (!Character.BaseStats.Visual.UsePostProcessingInDash) return;
            
            Character.PostProcessing.DoProcess<ChromaticAberration>(fx =>
            {
                var tween = DOTween.To(setter => fx.intensity.value = setter,
                        fx.intensity.value, 1f, DefaultDashingTime)
                    .SetEase(Character.BaseStats.Visual.DashPostProcessingCurve)
                    .Play();

                tween.onComplete += () => DOTween.To(
                        setter => fx.intensity.value = setter, 
                        fx.intensity.value, 0.05f, 0.1f)
                    .Play();
            });
        }

        private void DeactivateBarriersIfEnabled()
        {
            if (Character.BaseStats.Dash == CharacterBaseStats.DashType.FantomDash)
            {
                DeactivateBarrierColliders();
            }
        }

        private void ActivateBarriersIfEnabled()
        {
            if (Character.BaseStats.Dash == CharacterBaseStats.DashType.FantomDash)
            {
                ActivateBarrierColliders();
            }
        }

        private void StartTrailIfEnabled()
        {
            if (Character.BaseStats.Visual.EmitTrailIf is CharacterBaseStats.TrailCondition.Always or
                CharacterBaseStats.TrailCondition.OnDash)
            {
                _characterTrail.EnableTrail();
            }
        }

        private void StopTrailIfEnabled()
        {
            if (Character.BaseStats.Visual.EmitTrailIf is CharacterBaseStats.TrailCondition.Always or
                CharacterBaseStats.TrailCondition.OnDash)
            {
                _characterTrail.DisableTrail();
            }
        }
        
        #endregion

        #region Other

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
        
        #endregion
    }
}