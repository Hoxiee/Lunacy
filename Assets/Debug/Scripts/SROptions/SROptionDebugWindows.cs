using LunacyDebug.SROptions.Base;

namespace LunacyDebug.SROptions
{
    // ReSharper disable once InconsistentNaming
    public sealed class SROptionDebugWindows : SROption
    {
        public SROptionDebugWindows(DebugWindowViewer windowViewer)
        {
            InstallDebugWindows(windowViewer);
            InstallCloseWindows(windowViewer);
        }
        
        private void InstallCloseWindows(DebugWindowViewer windowViewer)
        {
            AddMethodOption("<color=green>Close Drawer</color>", windowViewer.CloseAll, "Windows", -1);
        }

        private void InstallDebugWindows(DebugWindowViewer windowViewer)
        {
            foreach (var window in windowViewer.Windows)
            {
                if (string.IsNullOrEmpty(window.name)) return;

                AddMethodOption(window.Name, window.Toggle, "Windows");
            }
        }
    }
}