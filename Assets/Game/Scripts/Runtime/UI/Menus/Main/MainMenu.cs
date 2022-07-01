using Game.Scripts.Runtime.Core.Infrastructure.Game;
using Game.Scripts.Runtime.UI.Menus.Settings;
using Kato.MenuManagement;
using UnityEditor;
using Zenject;
using Menu = Kato.MenuManagement.Menu;

namespace Game.Scripts.Runtime.UI.Menus.Main
{
    public sealed class MainMenu : Menu
    {
        private GameRunner _gameRunner;
        private MenuViewer _menuViewer;

        [Inject]
        public void Construct(GameRunner gameRunner, MenuViewer menuViewer)
        {
            _gameRunner = gameRunner;
            _menuViewer = menuViewer;
        }

        public void Button_Play()
        {
            _gameRunner.RequestState(_gameRunner.LobbyState);
        }

        public void Button_Settings()
        {
            _menuViewer.Show<SettingsMenu>();
        }

        public void Button_Exit()
        {
            #if UNITY_EDITOR
            EditorApplication.ExitPlaymode();
            #else
            UnityEngine.Application.Quit();
            #endif
        }
    }
}