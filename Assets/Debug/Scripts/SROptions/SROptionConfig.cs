using LunacyDebug.SROptions.Base;
using Plugins.RuntimeInspector.Scripts;

namespace LunacyDebug.SROptions
{
    // ReSharper disable once InconsistentNaming
    public sealed class SROptionConfig : SROption
    {
        private bool _inspectorVisibility;

        public SROptionConfig(InspectorViewer inspectorViewer)
        {
            InstallQuit();
            InstallHierarchyAndInspectorViewer(inspectorViewer);
            
            Install();
        }
        
        private void InstallQuit()
        {
            #if UNITY_EDITOR
            AddMethodOption(name: "Quit Game", callback: UnityEditor.EditorApplication.ExitPlaymode, category: "Control", sortPriority: -10);
            #else
            AddMethodOption(name: "Quit Game", callback: UnityEngine.Application.Quit, category: "Control", sortPriority: -10);
            #endif
        }
        
        private void InstallHierarchyAndInspectorViewer(InspectorViewer viewer)
        {
            if (viewer == null) return;
            
            AddVarOption("Hierarchy and Inspector",
                getter: () => _inspectorVisibility,
                setter: value =>
                {
                    _inspectorVisibility = value;
                    if (value) viewer.Open();
                    else viewer.Close();
                },
                category: "Tools",
                sortPriority: -10);
        }
    }
}