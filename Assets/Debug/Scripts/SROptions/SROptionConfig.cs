using Debug.Scripts.SROptions.Base;
using Plugins.RuntimeInspector.Scripts;
using UnityEngine;

namespace Debug.Scripts.SROptions
{
    // ReSharper disable once InconsistentNaming
    public sealed class SROptionConfig : SROption
    {
        private bool _hierarchyAndInspectorVisibility;

        public SROptionConfig(HierarchyAndInspectorViewer hierarchyAndInspectorViewer)
        {
            InstallQuit();
            InstallHierarchyAndInspectorViewer(hierarchyAndInspectorViewer);
        }

        private void InstallQuit()
        {
            AddMethodOption("Quit Game", Application.Quit, "Debug Config");
        }

        private void InstallHierarchyAndInspectorViewer(HierarchyAndInspectorViewer viewer)
        {
            if (viewer == null) return;
            
            AddVarOption("Hierarchy and Inspector",
                () => _hierarchyAndInspectorVisibility,
                value =>
                {
                    _hierarchyAndInspectorVisibility = value;
                    if (value) viewer.Open();
                    else viewer.Close();
                },
                "Debug Config");
        }
    }
}