using System.Linq;
using Kato.MenuManagement;
using Lunacy.Gameplay.Units.Player;
using Lunacy.Gameplay.Units.Player.Characters;
using Lunacy.Gameplay.Units.Player.Factories;
using Zenject;

namespace Lunacy.UI.Menus.Character
{
    public sealed class CharacterSelectionMenu : Menu
    {
        private MenuViewer _menuViewer;
        private IPlayerUnitFactory _playerUnitFactory;

        private PlayerUnit _player;
        private string _selectedCharacterId;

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
            _player = _playerUnitFactory.CreateLocal(UnityEngine.Vector2.zero);
        }

        public void Button_Start()
        {
            _menuViewer.HideCurrent(true);
            _player.ChangeCharacter(_selectedCharacterId);
        }
    }
}