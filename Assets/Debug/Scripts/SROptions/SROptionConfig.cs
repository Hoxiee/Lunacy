using Debug.Scripts.SROptions.Base;
using Game.Scripts.Runtime.Core.Infrastructure.Game;
using Game.Scripts.Runtime.Core.Network;
using Plugins.RuntimeInspector.Scripts;

namespace Debug.Scripts.SROptions
{
    // ReSharper disable once InconsistentNaming
    public sealed class SROptionConfig : SROption
    {
        private bool _hierarchyAndInspectorVisibility;
        
        private readonly GameRunner _gameRunner;

        public SROptionConfig(GameRunner gameRunner, HierarchyAndInspectorViewer hierarchyAndInspectorViewer)
        {
            _gameRunner = gameRunner;
            
            InstallQuit();
            InstallHierarchyAndInspectorViewer(hierarchyAndInspectorViewer);
        }
        
        private void InstallQuit()
        {
            #if UNITY_EDITOR
            AddMethodOption(name: "Quit Game", callback: UnityEditor.EditorApplication.ExitPlaymode, category: "Debug Config", sortPriority: -10);
            #else
            AddMethodOption(name: "Quit Game", callback: UnityEngine.Application.Quit, category: "Debug Config", sortPriority: -10);
            #endif
        }
        
        private void InstallHierarchyAndInspectorViewer(HierarchyAndInspectorViewer viewer)
        {
            if (viewer == null) return;
            
            AddVarOption("Hierarchy and Inspector",
                getter: () => _hierarchyAndInspectorVisibility,
                setter: value =>
                {
                    _hierarchyAndInspectorVisibility = value;
                    if (value) viewer.Open();
                    else viewer.Close();
                },
                category: "Debug Config",
                sortPriority: -10);
        }
    }
}