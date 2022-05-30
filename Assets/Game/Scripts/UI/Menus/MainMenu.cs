using Kato.MenuManagement;
using Zenject;

namespace Game.Scripts.UI.Menus
{
    public sealed class MainMenu : Menu
    {
        private MenuViewer _menuViewer;
        
        [Inject]
        public void Construct(MenuViewer menuViewer)
        {
            _menuViewer = menuViewer;
        }
        
        public void Button_SinglePlayer()
        {
            
        }

        public void Button_MultiPlayer()
        {
            
        }

        public void Button_Settings()
        {
            _menuViewer.Show<SettingsMenu>();
        }

        public void Button_Exit()
        {
            #if UNITY_EDITOR
            UnityEditor.EditorApplication.ExitPlaymode();
            #else
            Application.Quit();
            #endif
        }
    }
}