using Kato.MenuManagement;
using Lunacy.UI.Menus.Settings;
using UnityEditor;
using UnityEngine.SceneManagement;
using Zenject;
using Menu = Kato.MenuManagement.Menu;

namespace Lunacy.UI.Menus.Main
{
    public sealed class MainMenu : Menu
    {
        private MenuViewer _menuViewer;

        [Inject]
        public void Construct(MenuViewer menuViewer)
        {
            _menuViewer = menuViewer;
        }

        public void Button_Play()
        {
            SceneManager.LoadScene("LobbyScene", LoadSceneMode.Single);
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
            Application.Quit();
            #endif
        }
    }
}