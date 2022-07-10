using Game.Scripts.Runtime.Core.Infrastructure.Game;
using Game.Scripts.Runtime.Core.Network;
using Plugins.RuntimeInspector.Scripts;
using Sirenix.OdinInspector;
using UnityEngine;
using Zenject;

namespace Debug.Scripts.SROptions.Base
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
        private HierarchyAndInspectorViewer _hierarchyAndInspectorViewer;
        
        private GameRunner _gameRunner;
        
        private SROptionConfig _optionConfig;
        private SROptionDebugDrawers _optionDebugDrawers;
        private SROptionDebugWindows _optionDebugWindows;
        
        [Inject]
        public void Construct(GameRunner gameRunner)
        {
            _gameRunner = gameRunner;
        }
        
        public void Start()
        {
            InitializeOptions();
            InstallOptions();
        }
        
        private void InitializeOptions()
        {
            _optionConfig = new SROptionConfig(_gameRunner, _hierarchyAndInspectorViewer);
            _optionDebugDrawers = new SROptionDebugDrawers(_drawerViewer);
            _optionDebugWindows = new SROptionDebugWindows(_windowViewer);
        }
        
        private void InstallOptions()
        {
            _optionConfig.Install();
            _optionDebugDrawers.Install();
            _optionDebugWindows.Install();
        }
    }
}