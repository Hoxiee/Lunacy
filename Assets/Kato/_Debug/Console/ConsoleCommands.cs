using Kato._Debug;
using Kato.MenuManagement;
using Kato.MenuManagement.Dialog;
using UnityEngine;

// ReSharper disable once CheckNamespace
namespace CC.Console
{
    public class ConsoleCommandsMenuManager
    {
        #region WIN COMMANDS
        
        [RegisterCommand("Win", Help = "Open Windows Manager")]
        private static void ShowWindowsManager(string[] args)
        {
            DebugWindowManager.ToggleWindowsManager();
        }
        
        [RegisterCommand("Win.Menus", Help = "Open MenuManager window")]
        private static void ShowMenuManager(string[] args)
        {
            if (DebugWindowManager.ShowWindow("MenuManager") == false)
            {
                Console.LogError($"[DEBUG] Error when opening the Menu and Scene Manager");
            }
        }

        [RegisterCommand("Win.Scenes", Help = "Open SceneManager window")]
        private static void ShowSceneManager(string[] args)
        {
            ShowMenuManager(args);
        }

        [RegisterCommand("Win.Localization", Help = "Open LocalizationManager window")]
        private static void ShowLocalizationManager(string[] args)
        {
            if (DebugWindowManager.ShowWindow("LocalizationManager") == false)
            {
                Console.LogError($"[DEBUG] Error when opening the Localization Manager");
            }
        }

        #endregion

        #region MENU COMMANDS
        
        [RegisterCommand("Menu.Show", Help = "Open menu with MenuManager")]
        private static void Menu_Show(string[] args)
        {
            if (args.Length != 1)
            {
                Console.LogError($"[DEBUG] Menu.Show must have only 1 argument");
                return;
            }

            if (Object.FindObjectOfType<MenuSwitcher>().Show(args[0]) == false)
            {
                Console.LogError($"[DEBUG] MenuManager not contain menu \"{args[0]}\"");
            }
        }

        [RegisterCommand("Menu.Close", Help = "Close current menu")]
        private static void Menu_Close(string[] args)
        {
            var menuViewer = Object.FindObjectOfType<MenuSwitcher>();
            
            if (menuViewer.CurrentMenu != null)
            {
                menuViewer.CurrentMenu.Hide();
            }
        }

        [RegisterCommand("Menu.Last", Help = "Show last opened menu")]
        private static void Menu_Last(string[] args)
        {
            Object.FindObjectOfType<MenuSwitcher>().ShowLast();
        }
        
        #endregion
    }

    public class ConsoleCommandsTest
    {
        [RegisterCommand("Test.Dialog", Help = "Test dialog instance")]
        private static void TestDialog(string[] args)
        {
            var menuViewer = Object.FindObjectOfType<MenuSwitcher>();
            
            var dialog = new Dialog.DialogData("Test Dialog", "Dialog for debugging the dialog system")
                .AddButton("CANCEL", new Color(0.99607f, 0.77647f, 0.73725f, 1), () =>
                {
                    Console.Log("<color=red>Cancel</color>");
                    menuViewer.CloseDialog();
                })
                .AddButton("SUBMIT", new Color(0.85882f, 0.99607f, 0.73725f, 1), () =>
                {
                    Console.Log("<color=lime>Submit</color>");
                    menuViewer.ShowDialog(
                        new Dialog.DialogData("Test Dialog Info", "This dialog can be closed")
                            .AddButton("CLOSE", new Color(0.93725f, 0.75686f, 0.75686f, 1), () =>
                            {
                                Console.Log("<color=red>Close</color>");
                                menuViewer.CloseDialog();
                            }));
                });

            menuViewer.ShowDialog(dialog);
        }
    }
}