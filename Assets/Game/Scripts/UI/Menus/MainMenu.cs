using Kato.MenuManagement;

namespace Game.Scripts.UI.Menus
{
    public sealed class MainMenu : Menu
    {
        public void Button_SinglePlayer()
        {
            
        }

        public void Button_MultiPlayer()
        {
            
        }

        public void Button_Settings()
        {
            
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