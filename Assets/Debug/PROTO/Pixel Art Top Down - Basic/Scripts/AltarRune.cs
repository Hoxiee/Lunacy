using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Lunacy.Core.Infrastructure.Game;
using UnityEngine;
using Zenject;

namespace Debug.PROTO.Scripts
{
    public class AltarRune : MonoBehaviour
    {
        [SerializeField] private List<SpriteRenderer> _runes = new();
        [SerializeField] private float _duration = 3;
        [SerializeField] private float _triggeringDelay = 2;
        [SerializeField] private GameMode _triggeringGameMode = GameMode.Default;

        private GameRunner _gameRunner;
        
        [Inject]
        public void Construct(GameRunner gameRunner)
        {
            _gameRunner = gameRunner;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            LerpRunes(1);
            StartCoroutine(nameof(DoInvokeEventAfterDelay));
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            LerpRunes(0);
            StopCoroutine(nameof(DoInvokeEventAfterDelay));
        }

        private void LerpRunes(float fade)
        {
            foreach (var rune in _runes)
            {
                rune.DOFade(fade, _duration);
            }
        }

        private IEnumerator DoInvokeEventAfterDelay()
        {
            yield return new WaitForSeconds(_triggeringDelay);
            
            _gameRunner.RequestState(_gameRunner.GameplayState.WithGameMode(_triggeringGameMode));
        }
    }
}
