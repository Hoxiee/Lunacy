using System.Collections.Generic;
using Lunacy.Runtime.Core.Systems.MenuManagement;
using Lunacy.Runtime.Gameplay.Entities.Units.Character;
using Lunacy.Runtime.Gameplay.Entities.Units.Player;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Lunacy.Runtime.UI.Menus.Character
{
    public sealed class CharacterSelectionMenu : Menu
    {
        [SerializeField] private RectTransform _characterCard;
        [SerializeField] private RectTransform _charactersContainer;
        [Space]
        [SerializeField] private Button _startButton;

        private CharacterHolder _characters;
        private MenuViewer _menuViewer;
        private PlayerUnit _player;

        private string _selectedCharacter;
        
        private readonly List<string> _selectedCharacters = new();

        [Inject]
        public void Construct(MenuViewer menuViewer, CharacterHolder characters)
        {
            _menuViewer = menuViewer;
            _characters = characters;
        }

        private void Awake()
        {
            foreach (var character in _characters.AllCharacters)
            {
                // var obj = Instantiate(_characterCard.gameObject, _charactersContainer);
            }
            
            _startButton.onClick.AddListener(Button_Start);
        }

        public void SelectPlayer(PlayerUnit player)
        {
            if (player == null) return;
            
            _player = player;
            
            UpdatePlayerData();
        }

        private void Button_Start()
        {
            if (string.IsNullOrEmpty(_selectedCharacter)) return;
            // if (_selectedCharacters.Contains(_selectedCharacter)) return;

            if (_player.CurrentCharacter)
            {
                _selectedCharacters.Remove(_player.CurrentCharacter.Id);
            }

            _player.CharacterChanged += OnPlayerOnCharacterChanged;

            _player.RequestCharacterChange(_selectedCharacter);

            void OnPlayerOnCharacterChanged(CharacterUnit character)
            {
                _menuViewer.HideCurrent(true);
                _selectedCharacters.Add(_selectedCharacter);

                _player.CharacterChanged -= OnPlayerOnCharacterChanged;

                _player = null;
            }
        }

        private void UpdatePlayerData()
        {
            _startButton.interactable = _player;

            _selectedCharacter = _player.AvailableCharacters[0];
        }
    }
}