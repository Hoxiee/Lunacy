using Debug.Scripts.SROptions.Base;
using Plugins.RuntimeInspector.Scripts;

namespace Debug.Scripts.SROptions
{
    // ReSharper disable once InconsistentNaming
    public sealed class SROptionHierarchyAndInspector : SROption
    {
        public SROptionHierarchyAndInspector(HierarchyAndInspectorViewer viewer)
        {
            ToggleViewer(viewer);
        }

        private void ToggleViewer(HierarchyAndInspectorViewer viewer)
        {
            AddMethodOption("Hierarchy and Inspector", viewer.Toggle, "Debug");
        }
    }
}