using System.Collections.Generic;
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
        private Vector2 _direction;
        
        private readonly TrailCharacterModule _characterTrail;
        private readonly List<Collider2D> _deactivatedBarriers = new();
        
        private readonly LayerMask _barrierLayer = LayerMask.GetMask("FantomBarrier");
        
        public DashingState(CharacterBehaviour character, CharacterStateMachine stateMachine) : base(character, stateMachine)
        {
            _characterTrail = Character.ModuleResolver.Resolve<TrailCharacterModule>();
        }
        
        internal override void Enter()
        {
            Character.Animator.StartAnimation(CharacterConst.Animations.Dash);

            if (Character.IsOwner)
            {
                Enter_CalculateDirection();
            
                Enter_RunPostProcessingEffectsIfEnabled();
                Enter_DeactivateBarriersIfEnabled();
                Enter_StartTrailIfEnabled();
            }
            else
            {
                Enter_DeactivateBarriersIfEnabled();
                Enter_StartTrailIfEnabled();
            }
            
            ProcessDash();
        }
        
        internal override void Exit()
        {
            Character.Animator.StopAnimation();
            
            if (Character.IsOwner)
            {
                Exit_ActivateBarriersIfEnabled();
                Exit_StopTrailIfEnabled();
            }
            else
            {
                Exit_ActivateBarriersIfEnabled();
                Exit_StopTrailIfEnabled();
            }
        }
        
        private void ProcessDash()
        {
            var dashTween = DOTween
                .To(() => Character.Rigidbody.position, v => Character.Rigidbody.MovePosition(v),
                    Character.Rigidbody.position + _direction * Character.BaseStats.DashLength,
                    Character.BaseStats.DashDuration)
                .SetUpdate(UpdateType.Fixed)
                .SetEase(Character.BaseStats.DashEase);
            
            dashTween.onComplete += () => 
            {
                if (!Character.IsOwner) return;
                
                Character.Rigidbody.velocity = Vector2.zero;

                Character.ChangeState(
                    Character.Input.actions[CharacterConst.InputActions.Walk].ReadValue<Vector2>().magnitude > 0
                        ? CharacterBehaviour.State.Walking
                        : CharacterBehaviour.State.Standing);
            };
        }
        
        private void Enter_CalculateDirection()
        {
            _direction = Character.Rigidbody.velocity.normalized.magnitude > 0
                ? Character.Rigidbody.velocity.normalized
                : new Vector2((int)Character.Direction, 0);
        }
        
        private void Enter_RunPostProcessingEffectsIfEnabled()
        {
            if (!Character.BaseStats.Visual.UsePostProcessingInDash) return;
            
            Character.PostProcessing.DoProcess<ChromaticAberration>(fx =>
            {
                var tween = DOTween
                    .To(setter => fx.intensity.value = setter,
                        fx.intensity.value, 1f, Character.BaseStats.DashDuration)
                    .SetEase(Character.BaseStats.Visual.DashPostProcessingCurve)
                    .Play();

                tween.onComplete += () => DOTween
                    .To(
                        setter => fx.intensity.value = setter, 
                        fx.intensity.value, 0.05f, 0.1f)
                    .Play();
            });
        }

        private void Enter_DeactivateBarriersIfEnabled()
        {
            if (Character.BaseStats.Dash == CharacterBaseStats.DashType.FantomDash)
            {
                DeactivateBarrierColliders();
            }
        }

        private void Enter_StartTrailIfEnabled()
        {
            if (Character.BaseStats.Visual.EmitTrailIf is 
                CharacterBaseStats.TrailCondition.Always or
                CharacterBaseStats.TrailCondition.OnDash)
            {
                _characterTrail.EnableTrail();
            }
        }

        private void Exit_ActivateBarriersIfEnabled()
        {
            if (Character.BaseStats.Dash == CharacterBaseStats.DashType.FantomDash)
            {
                ActivateBarrierColliders();
            }
        }

        private void Exit_StopTrailIfEnabled()
        {
            if (Character.BaseStats.Visual.EmitTrailIf is 
                CharacterBaseStats.TrailCondition.Always or
                CharacterBaseStats.TrailCondition.OnDash)
            {
                _characterTrail.DisableTrail();
            }
        }

        private void DeactivateBarrierColliders()
        {
            var hits = Physics2D.RaycastAll(
                Character.Collider.transform.position, _direction.normalized,
                Character.BaseStats.DashLength, _barrierLayer);
            
            if (hits.Length == 0) return;
            
            foreach (var hit in hits)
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