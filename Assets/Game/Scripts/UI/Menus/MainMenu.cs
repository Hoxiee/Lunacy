using Kato.MenuManagement;
using Zenject;

namespace Game.Scripts.UI.Menus
{
    public sealed class MainMenu : Menu
    {
        private MenuSwitcher _menuSwitcher;
        
        [Inject]
        public void Construct(MenuSwitcher menuSwitcher)
        {
            _menuSwitcher = menuSwitcher;
        }
        
        public void Button_SinglePlayer()
        {
            
        }

        public void Button_MultiPlayer()
        {
            
        }

        public void Button_Settings()
        {
            _menuSwitcher.Show<SettingsMenu>();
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