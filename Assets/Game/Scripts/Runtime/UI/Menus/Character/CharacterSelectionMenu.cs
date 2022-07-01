using System.Collections.Generic;
using System.Linq;
using Game.Scripts.Runtime.Gameplay.Units.Player;
using Game.Scripts.Runtime.Gameplay.Units.Player.Characters;
using Kato.MenuManagement;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Game.Scripts.Runtime.UI.Menus.Character
{
    public sealed class CharacterSelectionMenu : Menu
    {
        [SerializeField] private RectTransform _characterCard;
        [SerializeField] private RectTransform _charactersContainer;
        [Space]
        [SerializeField] private Button _startButton;

        private MenuViewer _menuViewer;
        private PlayerUnit _player;
        private CharactersHolder _characters;

        private string _selectedCharacterId;

        private readonly List<string> _alreadySelectedCharactersId = new();

        [Inject]
        public void Construct(MenuViewer menuViewer, CharactersHolder characters)
        {
            _menuViewer = menuViewer;
            _characters = characters;

            _menuViewer.GetMenu<CharacterSelectionMenu>().SelectPlayer(_player);
        }

        private void Start()
        {
            foreach (var character in _characters.AllCharacters.Select(x => x.BaseStats))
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
            if (string.IsNullOrEmpty(_selectedCharacterId)) return;
            if (_alreadySelectedCharactersId.Contains(_selectedCharacterId)) return;
            
            if (_player.CurrentCharacter)
            {
                _alreadySelectedCharactersId.Remove(_player.CurrentCharacter.Id);
            }
            
            if (!_player.ChangeCharacter(_selectedCharacterId)) return;
            
            _menuViewer.HideCurrent(true);
            _alreadySelectedCharactersId.Add(_selectedCharacterId);
        }

        private void UpdatePlayerData()
        {
            _startButton.interactable = _player;

            _selectedCharacterId = _player.AvailableCharacters[0];
        }
    }
}