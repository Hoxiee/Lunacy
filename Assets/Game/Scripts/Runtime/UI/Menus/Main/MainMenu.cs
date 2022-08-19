using Lunacy.Runtime.Core.Infrastructure.Game;
using Lunacy.Runtime.Core.Systems.MenuManagement;
using Lunacy.Runtime.UI.Menus.Settings;
using UnityEditor;
using Zenject;
using Menu = Lunacy.Runtime.Core.Systems.MenuManagement.Menu;

namespace Lunacy.Runtime.UI.Menus.Main
{
    public sealed class MainMenu : Core.Systems.MenuManagement.Menu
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