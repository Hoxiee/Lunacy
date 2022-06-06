using Kato.MenuManagement;
using Lunacy.UI.Menus.Character.Selection.SinglePlayer;
using Lunacy.UI.Menus.Settings;
using UnityEditor;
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
            _menuViewer.Show<CharacterSelectionMenu>(destroy: true);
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