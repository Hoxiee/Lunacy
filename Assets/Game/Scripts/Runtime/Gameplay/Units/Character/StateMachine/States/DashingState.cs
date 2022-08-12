using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Game.Scripts.Runtime.Gameplay.Environment;
using Game.Scripts.Runtime.Gameplay.Units.Character.Data;
using Game.Scripts.Runtime.Gameplay.Units.Character.Modules;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Game.Scripts.Runtime.Gameplay.Units.Character.StateMachine.States
{
    public sealed class DashingState : CharacterState
    {
        private Vector2 _direction;
        
        private readonly bool _isFantom;
        private readonly bool _hasTrail;
        
        private readonly TrailCharacterModule _characterTrail;
        private readonly List<Collider2D> _deactivatedBarriers = new();
        
        private readonly LayerMask _barrierLayer = LayerMask.GetMask("FantomBarrier");
        
        public DashingState(CharacterUnit character, CharacterStateMachine stateMachine) : base(character, stateMachine)
        {
            _characterTrail = Character.ModuleResolver.Resolve<TrailCharacterModule>();
            
            _hasTrail = Character.BaseStats.Visual.EmitTrailIf.HasFlag(TrailCondition.Dashing);
        }
        
        internal override void Enter()
        {
            CalculateDirection();
            
            if (Character.BaseStats.Movement.Dash.Type is DashType.Dash)
            {
                PerformDash();

                if (Character.IsOwner)
                {
                    Enter_RunPostProcessingEffectsIfEnabled();
                    Enter_DeactivateBarriersIfEnabled();
                    Enter_StartTrailIfEnabled();
                }
                else
                {
                    Enter_DeactivateBarriersIfEnabled();
                    Enter_StartTrailIfEnabled();
                }
            }
            else if (Character.BaseStats.Movement.Dash.Type is DashType.Blink)
            {
                UniTask.Void(PerformBlink);
                
                if (Character.IsOwner)
                {
                    Enter_RunPostProcessingEffectsIfEnabled();
                    Enter_DeactivateBarriersIfEnabled(false);
                }
                else
                {
                    Enter_DeactivateBarriersIfEnabled(false);
                }
            }
        }
        
        internal override void Exit()
        {
            Character.Animator.StopAnimation();
            
            if (Character.IsOwner)
            {
                Exit_ActivateBarriersIfEnabled(Character.BaseStats.Movement.Dash.Type != DashType.Blink);
                Exit_StopTrailIfEnabled();
            }
            else
            {
                Exit_ActivateBarriersIfEnabled(Character.BaseStats.Movement.Dash.Type != DashType.Blink);
                Exit_StopTrailIfEnabled();
            }
        }
        
        private void PerformDash()
        {
            Character.Animator.StartAnimation(CharacterConst.Animations.Dash);
            
            var dashTween = DOTween
                .To(() => Character.Rigidbody.position, v => Character.Rigidbody.MovePosition(v),
                    Character.Rigidbody.position + _direction * Character.BaseStats.Movement.Dash.Length,
                    Character.BaseStats.Movement.Dash.Duration)
                .SetUpdate(UpdateType.Fixed)
                .SetEase(Character.BaseStats.Movement.Dash.Ease);

            dashTween.onComplete += () => 
            {
                if (!Character.IsOwner) return;
                
                Character.Rigidbody.velocity = Vector2.zero;

                if (Character.Input.actions[CharacterConst.InputActions.Walk].ReadValue<Vector2>().magnitude > 0)
                {
                    Character.ChangeState<WalkingState>();
                }
                else
                {
                    Character.ChangeState<StandingState>();
                }
            };
        }

        private async UniTaskVoid PerformBlink()
        {
            Character.Animator.StartAnimation(CharacterConst.Animations.BlinkBegin, false);

            Character.Rigidbody.velocity = Vector2.zero;

            await UniTask.Delay(
                (int) (Character.BaseStats.Movement.Dash.Duration * 1000),
                delayTiming: PlayerLoopTiming.FixedUpdate);

            Character.Rigidbody.MovePosition(Character.Rigidbody.position + _direction * Character.BaseStats.Movement.Dash.Length);

            Character.Animator.StartAnimation(CharacterConst.Animations.BlinkEnd, false);

            Character.Animator.AnimationFinished += ChangeState;

            void ChangeState()
            {
                if (Character.Input.actions[CharacterConst.InputActions.Walk].ReadValue<Vector2>().magnitude > 0)
                {
                    Character.ChangeState<WalkingState>();
                }
                else
                {
                    Character.ChangeState<StandingState>();
                }

                Character.Animator.AnimationFinished -= ChangeState;
            }
        }

        private void CalculateDirection()
        {
            _direction = Character.Rigidbody.velocity.normalized.magnitude > 0
                ? Character.Rigidbody.velocity.normalized
                : new Vector2((int)Character.Direction, 0);
        }
        
        private void Enter_RunPostProcessingEffectsIfEnabled()
        {
            if (!Character.BaseStats.Visual.UsePostProcessEffects) return;
            
            Character.PostProcessing.DoProcess<ChromaticAberration>(fx =>
            {
                var tween = DOTween
                    .To(setter => fx.intensity.value = setter,
                        fx.intensity.value, 1f, Character.BaseStats.Movement.Dash.Duration)
                    .SetEase(Character.BaseStats.Visual.DashPostProcessingCurve)
                    .Play();

                tween.onComplete += () => DOTween
                    .To(
                        setter => fx.intensity.value = setter, 
                        fx.intensity.value, 0.05f, 0.1f)
                    .Play();
            });
        }
        
        private void Enter_DeactivateBarriersIfEnabled(bool fade = true)
        {
            if (Character.BaseStats.Movement.Dash.Fantom)
            {
                DeactivateBarrierColliders(fade);
            }
        }
        
        private void Enter_StartTrailIfEnabled()
        {
            if (_hasTrail)
            {
                _characterTrail.EnableTrail();
            }
        }
        
        private void Exit_ActivateBarriersIfEnabled(bool fade = true)
        {
            if (Character.BaseStats.Movement.Dash.Fantom)
            {
                ActivateBarrierColliders(fade);
            }
        }
        
        private void Exit_StopTrailIfEnabled()
        {
            if (_hasTrail)
            {
                _characterTrail.DisableTrail();
            }
        }
        
        private void DeactivateBarrierColliders(bool fade)
        {
            // ReSharper disable once Unity.PreferNonAllocApi
            var hits = Physics2D.RaycastAll(
                Character.Collider.transform.position, _direction.normalized,
                Character.BaseStats.Movement.Dash.Length, _barrierLayer);
            
            if (hits.Length == 0) return;
            
            foreach (var hit in hits)
            {
                if (hit.transform.TryGetComponent<FantomBarrier>(out var barrier))
                {
                    barrier.DeactivateBarrierForTarget(Character.Collider, fade);
                }
                
                _deactivatedBarriers.Add(hit.collider);
            }
        }
        
        private void ActivateBarrierColliders(bool fade)
        {
            foreach (var collider in _deactivatedBarriers)
            {
                if (collider.TryGetComponent<FantomBarrier>(out var barrier))
                {
                    barrier.ActivateBarrierForTarget(Character.Collider, fade);
                }
            }
            
            _deactivatedBarriers.Clear();
        }
    }
}