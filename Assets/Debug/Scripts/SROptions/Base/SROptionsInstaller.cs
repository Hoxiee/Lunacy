using Mirror;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Debug.Scripts.SROptions.Base
{
    // ReSharper disable once InconsistentNaming
    public sealed class SROptionsInstaller : MonoBehaviour
    {
        [FoldoutGroup("Windows")]
        [SerializeField]
        private RectTransform _windowsContainer;

        private SROptionDebugWindows _optionDebugWindows;
        private SROptionConfig _optionConfig;

        public void Start()
        {
            InitializeOptions();
            InstallOptions();
        }

        private void InitializeOptions()
        {
            _optionConfig = new SROptionConfig(FindObjectOfType<NetworkManagerHUD>());
            _optionDebugWindows = new SROptionDebugWindows(_windowsContainer);
        }

        private void InstallOptions()
        {
            _optionConfig.Install();
            _optionDebugWindows.Install();
        }
    }
}