using System.Collections;
using Game.Scripts.Runtime.Gameplay.Units.Player;
using Game.Scripts.Runtime.Gameplay.Units.Player.Characters;
using Sirenix.OdinInspector;
using SRDebugger;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Debug.Scripts.Components.Drawers
{
    public sealed class DDrawerCharacterSelection : DebugDrawer
    {
        [FoldoutGroup("General")] [SerializeField] private CharactersHolder _characters;
        [FoldoutGroup("Components")] [SerializeField] private RectTransform _content;
        [FoldoutGroup("Components")] [SerializeField] private Button _buttonPrefab;

        private PlayerUnit _player;

        public override void Init()
        {
            StartCoroutine(FindPlayerWithDelayRoutine());
        }

        public void ManualButtonsUpdate()
        {
            DestroyButtons();
            InstantiateButtons();
        }

        private void InstantiateButtons()
        {
            foreach (var character in _characters.AllCharacters)
            {
                var characterButton = Instantiate(_buttonPrefab, _content);
                characterButton.gameObject.SetActive(true);
                
                characterButton.GetComponentInChildren<TextMeshProUGUI>().SetText($"{character.Id} ({character.Name})");
                
                characterButton.onClick.AddListener(() =>
                {
                    _player.RpcChangeCharacter(character.Id, false);
                });
            }
        }

        private void DestroyButtons()
        {
            var buttons = _content.GetComponentsInChildren<Button>();

            if (buttons == null) return;

            foreach (var button in buttons)
            {
                Destroy(button.gameObject);
            }
        }

        private IEnumerator FindPlayerWithDelayRoutine()
        {
            var option = OptionDefinition.FromMethod("Character Selection", Toggle, "Debug Drawers");
            
            while (Application.isPlaying)
            {
                if (_player)
                {
                    yield return new WaitForSeconds(30);
                }
                else
                {
                    if (DebugDrawerViewer.Drawers.Contains(this))
                    {
                        DebugDrawerViewer.RemoveDrawer(this);
                        SRDebug.Instance.RemoveOption(option);
                    }

                    foreach (var player in FindObjectsOfType<PlayerUnit>())
                    {
                        if (!player.IsOwner) continue;
                        
                        _player = player;
                        
                        ManualButtonsUpdate();
                        
                        DebugDrawerViewer.AddDrawer(this);
                        SRDebug.Instance.AddOption(option); }

                    yield return new WaitForSeconds(5);
                }
            }
        }
    }
}