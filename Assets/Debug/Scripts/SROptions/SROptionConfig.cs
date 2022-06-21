using Debug.Scripts.SROptions.Base;
using Mirror;

namespace Debug.Scripts.SROptions
{
    // ReSharper disable once InconsistentNaming
    public sealed class SROptionConfig : SROption
    {
        private bool _networkManagerHudVisibility;

        public SROptionConfig(NetworkManagerHUD networkManagerHUD)
        {
            InstallNetworkManagerHUD(networkManagerHUD);
        }

        private void InstallNetworkManagerHUD(NetworkManagerHUD networkManagerHUD)
        {
            if (networkManagerHUD == null) return;

            _networkManagerHudVisibility = networkManagerHUD.gameObject.activeSelf;

            AddVarOption("Network Manager HUD",
                () => _networkManagerHudVisibility,
                value =>
                {
                    _networkManagerHudVisibility = value;
                    networkManagerHUD.gameObject.SetActive(_networkManagerHudVisibility);
                },
                "Debug Config");
        }
    }
}