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
        
        [FoldoutGroup("Drawers")]
        [SerializeField]
        private DebugDrawerViewer _drawerViewer;

        private SROptionConfig _optionConfig;
        private SROptionDebugDrawers _optionDebugDrawers;
        private SROptionDebugWindows _optionDebugWindows;

        public void Start()
        {
            InitializeOptions();
            InstallOptions();
        }

        private void InitializeOptions()
        {
            _optionConfig = new SROptionConfig(FindObjectOfType<NetworkManagerHUD>());
            _optionDebugDrawers = new SROptionDebugDrawers(_drawerViewer);
            _optionDebugWindows = new SROptionDebugWindows(_windowsContainer);
        }

        private void InstallOptions()
        {
            _optionConfig.Install();
            _optionDebugDrawers.Install();
            _optionDebugWindows.Install();
        }
    }
}