using System.Collections.Generic;
using System.Linq;
using Kato.MenuManagement;
using Lunacy.Gameplay.Units.Player;
using Lunacy.Gameplay.Units.Player.Characters;
using Lunacy.Gameplay.Units.Player.Factories;
using UnityEngine;
using Zenject;

namespace Lunacy.UI.Menus.Character
{
    public sealed class CharacterSelectionMenu : Menu
    {
        private MenuViewer _menuViewer;
        private IPlayerUnitFactory _playerUnitFactory;

        private PlayerUnit _player;
        private string _selectedCharacterId;

        private readonly List<string> _alreadySelectedCharactersId = new();

        [Inject]
        public void Construct(MenuViewer menuViewer, IPlayerUnitFactory playerUnitFactory)
        {
            _menuViewer = menuViewer;
            _playerUnitFactory = playerUnitFactory;
        }

        // TODO: Remove after adding functional
        [Inject]
        public void Construct(CharactersData characters)
        {
            _selectedCharacterId = characters.AllCharacters.First().ID;
        }

        private void Start()
        {
            _player = _playerUnitFactory.Create(Vector2.zero, true);
        }

        public void Button_Start()
        {
            if (string.IsNullOrEmpty(_selectedCharacterId)) return;
            // if (NetworkClient.isConnected && _alreadySelectedCharactersId.Contains(_selectedCharacterId)) return;

            _menuViewer.HideCurrent(true);

            if (_player.CurrentCharacter)
            {
                _alreadySelectedCharactersId.Remove(_player.CurrentCharacter.ID);
            }
            
            _player.ChangeCharacter(_selectedCharacterId);
            _alreadySelectedCharactersId.Add(_selectedCharacterId);
        }
    }
}