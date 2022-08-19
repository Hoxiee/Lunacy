using Plugins.RuntimeInspector.Scripts;
using Sirenix.OdinInspector;
using UnityEngine;

namespace LunacyDebug.SROptions.Base
{
    // ReSharper disable once InconsistentNaming
    [DefaultExecutionOrder(999)]
    public sealed class SROptionsInstaller : MonoBehaviour
    {
        [FoldoutGroup("Viewers")]
        [SerializeField]
        private DebugWindowViewer _windowViewer;
        
        [FoldoutGroup("Viewers")]
        [SerializeField]
        private DebugDrawerViewer _drawerViewer;
        
        [FoldoutGroup("Viewers")]
        [SerializeField]
        private InspectorViewer _inspectorViewer;

        private SROptionTests _optionTests;
        private SROptionConfig _optionConfig;
        private SROptionDebugDrawers _optionDebugDrawers;
        private SROptionDebugWindows _optionDebugWindows;

        public void Start()
        {
            _optionTests = new SROptionTests();
            _optionConfig = new SROptionConfig(_inspectorViewer);
            _optionDebugDrawers = new SROptionDebugDrawers(_drawerViewer);
            _optionDebugWindows = new SROptionDebugWindows(_windowViewer);
        }
        
        private void InitializeOptions()
        {
            _optionTests = new SROptionTests();
            _optionConfig = new SROptionConfig(_inspectorViewer);
            _optionDebugDrawers = new SROptionDebugDrawers(_drawerViewer);
            _optionDebugWindows = new SROptionDebugWindows(_windowViewer);
        }
    }
}