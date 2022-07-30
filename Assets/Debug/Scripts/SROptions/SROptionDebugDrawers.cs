using LunacyDebug.Debug.Scripts.SROptions.Base;

namespace LunacyDebug.Debug.Scripts.SROptions
{
    // ReSharper disable once InconsistentNaming
    public sealed class SROptionDebugDrawers : SROption
    {
        public SROptionDebugDrawers(DebugDrawerViewer drawerViewer)
        {
            InstallCloseDrawers(drawerViewer);
            InstallDebugDrawers(drawerViewer);
        }

        private void InstallCloseDrawers(DebugDrawerViewer drawerViewer)
        {
            AddMethodOption("Close Drawer", drawerViewer.CloseAll, "Debug Drawers", -1);
        }

        private void InstallDebugDrawers(DebugDrawerViewer drawerViewer)
        {
            foreach (var drawer in drawerViewer.Drawers)
            {
                if (string.IsNullOrEmpty(drawer.name)) return;

                AddMethodOption(drawer.Name, drawer.Toggle, "Debug Drawers");
            }
        }
    }
}