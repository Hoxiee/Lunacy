using System.Collections.Generic;
using System.Linq;
using FishNet;
using FishNet.Transporting;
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
        private CharactersData _characters;
        private string _selectedCharacterId;

        private readonly List<string> _alreadySelectedCharactersId = new();

        [Inject]
        public void Construct(MenuViewer menuViewer, IPlayerUnitFactory playerUnitFactory, CharactersData characters)
        {
            _menuViewer = menuViewer;
            _playerUnitFactory = playerUnitFactory;
            _characters = characters;
        }
 
        private void Start()
        {
            InstanceFinder.ServerManager.StartConnection();
            InstanceFinder.ClientManager.StartConnection();

            InstanceFinder.ServerManager.OnServerConnectionState += OnServerConnected;
        }
        
        private void OnServerConnected(ServerConnectionStateArgs obj)
        {
            _player = _playerUnitFactory.Create(Vector2.zero, true);

            InstanceFinder.ServerManager.Spawn(_player.gameObject, InstanceFinder.ClientManager.Connection);
            
            _selectedCharacterId = _player.AvailableCharacters.First();
        }

        
        
        // TODO: Add spawn with RPC

        public void Button_Start()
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
    }
}