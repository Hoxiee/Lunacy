using Debug.Scripts.SROptions.Base;
using Plugins.RuntimeInspector.Scripts;

namespace Debug.Scripts.SROptions
{
    // ReSharper disable once InconsistentNaming
    public sealed class SROptionConfig : SROption
    {
        // private bool _networkManagerHudVisibility;
        private bool _hierarchyAndInspectorVisibility;

        public SROptionConfig(HierarchyAndInspectorViewer hierarchyAndInspectorViewer)
        {
            // InstallNetworkManagerHUD(networkManagerHUD);
            InstallHierarchyAndInspectorViewer(hierarchyAndInspectorViewer);
        }

        // private void InstallNetworkManagerHUD(NetworkManagerHUD networkManagerHUD)
        // {
        //     if (networkManagerHUD == null) return;
        //
        //     _networkManagerHudVisibility = networkManagerHUD.enabled;
        //
        //     AddVarOption("Network Manager HUD",
        //         () => _networkManagerHudVisibility,
        //         value =>
        //         {
        //             _networkManagerHudVisibility = value;
        //             networkManagerHUD.enabled = value;
        //         },
        //         "Debug Config");
        // }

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