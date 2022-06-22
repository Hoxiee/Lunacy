using System.Linq;
using Debug.Scripts.SROptions.Base;

namespace Debug.Scripts.SROptions
{
    // ReSharper disable once InconsistentNaming
    public sealed class SROptionDebugDrawers : SROption
    {
        public SROptionDebugDrawers(DebugDrawerViewer drawerViewer)
        {
            InstallDebugDrawers(drawerViewer);
        }

        private void InstallDebugDrawers(DebugDrawerViewer drawerViewer)
        {
            foreach (var drawer in drawerViewer.Drawers.Where(drawer => !string.IsNullOrEmpty(drawer.Name)))
            {
                AddMethodOption(drawer.Name, drawer.Toggle, "Debug Drawers");
            }
        }
    }
}