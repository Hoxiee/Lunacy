using Lunacy.Runtime.Core.Systems.DialogManagement;
using LunacyDebug.SROptions.Base;
using UnityEngine;

namespace LunacyDebug.SROptions
{
    // ReSharper disable once InconsistentNaming
    public sealed class SROptionTests : SROption
    {
        private DialogViewer _dialogViewer;

        public SROptionTests()
        {
            InstallTestDialogs();
            
            Install();
        }

        private void InstallTestDialogs()
        {
            var dialogNormal = new DialogBuilder()
                .SetHeader("Test dialog")
                .SetMessage("Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris nisi ut aliquip ex ea commodo consequat. Duis aute irure dolor in reprehenderit in voluptate velit esse cillum dolore eu fugiat nulla pariatur. Excepteur sint occaecat cupidatat non proident, sunt in culpa qui officia deserunt mollit anim id est laborum.")
                .SetSeparator(true)
                .AddButton("OK", () => Debug.Log("Dialog: OK"), DialogBuilder.ColorConfirm)
                .AddButton("CANCEL", () => { Debug.Log("Dialog: CANCEL"); _dialogViewer.CloseDialog(); }, DialogBuilder.ColorCancel)
                .AddButton("A BIG USELESS BUTTON", null);
            
            var dialogWithoutSeparator = new DialogBuilder()
                .SetHeader("Test dialog")
                .SetMessage("Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris.")
                .SetSeparator(false)
                .AddButton("OK", () => Debug.Log("Dialog: OK"), DialogBuilder.ColorConfirm)
                .AddButton("CANCEL", () => { Debug.Log("Dialog: CANCEL"); _dialogViewer.CloseDialog(); }, DialogBuilder.ColorCancel)
                .AddButton("A BIG USELESS BUTTON", null);

            var dialogWithoutHeader = new DialogBuilder()
                .SetMessage("Lorem ipsum dolor sit amet, <color=red>consectetur adipiscing elit</color>, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris.")
                .SetSeparator(true)
                .AddButton("OK", () => Debug.Log("Dialog: OK"), DialogBuilder.ColorConfirm)
                .AddButton("CANCEL", () => { Debug.Log("Dialog: CANCEL"); _dialogViewer.CloseDialog(); }, DialogBuilder.ColorCancel)
                .AddButton("A BIG USELESS BUTTON", null);
            
            AddMethodOption(
                name: "Normal Dialog",
                callback: () =>
                {
                    _dialogViewer ??= Object.FindObjectOfType<DialogViewer>();

                    if (!_dialogViewer) return;
                    _dialogViewer.ShowDialog(dialogNormal);
                },
                category: "Tests", 10);

            AddMethodOption(
                name: "Dialog Without Separator",
                callback: () =>
                {
                    _dialogViewer ??= Object.FindObjectOfType<DialogViewer>();

                    if (!_dialogViewer) return;
                    _dialogViewer.ShowDialog(dialogWithoutSeparator);
                },
                category: "Tests", 10);

            AddMethodOption(
                name: "Dialog Without Header",
                callback: () =>
                {
                    _dialogViewer ??= Object.FindObjectOfType<DialogViewer>();

                    if (!_dialogViewer) return;
                    _dialogViewer.ShowDialog(dialogWithoutHeader);
                },
                category: "Tests", 10);
        }
    }
}