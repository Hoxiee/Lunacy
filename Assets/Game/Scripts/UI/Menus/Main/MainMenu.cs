using Game.Scripts.UI.Menus.Character.Selection.MultiPlayer;
using Game.Scripts.UI.Menus.Character.Selection.SinglePlayer;
using Game.Scripts.UI.Menus.Settings;
using Kato.MenuManagement;
using UnityEditor;
using UnityEngine;
using Zenject;
using Menu = Kato.MenuManagement.Menu;

namespace Game.Scripts.UI.Menus.Main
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
            _menuViewer.Show<CharacterSinglePlayerSelectionMenu>();
        }

        public void Button_MultiPlayer()
        {
            _menuViewer.Show<CharacterMultiPlayerSelectionMenu>();
        }

        public void Button_Settings()
        {
            Debug.Log(_menuViewer);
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