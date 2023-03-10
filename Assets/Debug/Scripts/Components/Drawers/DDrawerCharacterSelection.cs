using System.Collections;
using Lunacy.Runtime.Core.Systems.TabSystem;
using Lunacy.Runtime.Gameplay.Entities.Units.Character;
using Lunacy.Runtime.Gameplay.Entities.Units.Player;
using Sirenix.OdinInspector;
using SRDebugger;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LunacyDebug.Components.Drawers
{
    public sealed class DDrawerCharacterSelection : DebugDrawer
    {
        [FoldoutGroup("General")] [SerializeField] private CharacterHolder _characters;
        [FoldoutGroup("Components")] [SerializeField] private RectTransform _content;
        [FoldoutGroup("Components")] [SerializeField] private TabButton _tabPrefab;
        [FoldoutGroup("Components")] [SerializeField] private TMP_InputField _inputField;

        private string _selectedCharacter;
        private PlayerUnit _player;

        public override void Init()
        {
            
        }

        public void Setup(PlayerUnit player)
        {
            _player = player;
            
            if (!_player) return;
            
            DebugDrawerViewer.AddDrawer(this);
            
            ManualTabsUpdate();
        }

        public void ManualTabsUpdate()
        {
            DestroyTabs();
            InstantiateTabs();
        }

        public void Button_Change()
        {
            if (!string.IsNullOrEmpty(_selectedCharacter))
            {
                if (string.IsNullOrEmpty(_inputField.text) || _inputField.text == "0")
                {
                    _player.RequestCharacterChange(_selectedCharacter, false);
                }
                else
                {
                    if (int.TryParse(_inputField.text, out var time))
                    {
                        _player.RequestTemporarilyCharacterChange(_selectedCharacter, time, false);
                    }
                }
            }
        }

        private void InstantiateTabs()
        {
            foreach (var character in _characters.AllCharacters)
            {
                var characterTab = Instantiate(_tabPrefab, _content);
                characterTab.gameObject.SetActive(true);

                characterTab.name = $"Tab {character.Id} ({character.Name})";
                characterTab.GetComponentInChildren<TextMeshProUGUI>().SetText($"{character.Id} ({character.Name})");

                characterTab.TabEvents.selectionEvents.OnTabSelected.AddListener(() =>
                {
                    _selectedCharacter = character.Id;
                });
                
                characterTab.TabEvents.selectionEvents.OnTabDeselected.AddListener(() =>
                {
                    _selectedCharacter = null;
                });
            }
        }

        private void DestroyTabs()
        {
            var buttons = _content.GetComponentsInChildren<Button>();

            if (buttons == null) return;

            foreach (var button in buttons)
            {
                Destroy(button.gameObject);
            }
        }
        
        private IEnumerator Routine_FindPlayerWithDelay()
        {
            var option = OptionDefinition.FromMethod("Character Selection", Toggle, "Drawers");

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

                        ManualTabsUpdate();

                        DebugDrawerViewer.AddDrawer(this);
                        SRDebug.Instance.AddOption(option);
                    }

                    yield return new WaitForSeconds(5);
                }
            }
        }
    }
}