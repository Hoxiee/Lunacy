using LunacyDebug.SROptions.Base;

namespace LunacyDebug.SROptions
{
    // ReSharper disable once InconsistentNaming
    public sealed class SROptionDebugDrawers : SROption
    {
        public SROptionDebugDrawers(DebugDrawerViewer drawerViewer)
        {
            InstallCloseDrawers(drawerViewer);
            InstallDebugDrawers(drawerViewer);
            
            Install();
        }

        private void InstallCloseDrawers(DebugDrawerViewer drawerViewer)
        {
            AddMethodOption("<b><color=red>Close Drawer</color></b>", drawerViewer.CloseAll, "Drawers", -1);
        }

        private void InstallDebugDrawers(DebugDrawerViewer drawerViewer)
        {
            foreach (var drawer in drawerViewer.Drawers)
            {
                if (string.IsNullOrEmpty(drawer.name)) return;

                AddMethodOption(drawer.Name, drawer.Toggle, "Drawers");
            }
        }
    }
}