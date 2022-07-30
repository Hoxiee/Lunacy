using LunacyDebug.Debug.Scripts.SROptions.Base;

namespace LunacyDebug.Debug.Scripts.SROptions
{
    // ReSharper disable once InconsistentNaming
    public sealed class SROptionDebugWindows : SROption
    {
        public SROptionDebugWindows(DebugWindowViewer windowViewer)
        {
            InstallDebugWindows(windowViewer);
        }

        private void InstallDebugWindows(DebugWindowViewer windowViewer)
        {
            foreach (var window in windowViewer.Windows)
            {
                if (string.IsNullOrEmpty(window.name)) return;

                AddMethodOption(window.Name, window.Toggle, "Debug Windows");
            }
        }
    }
}