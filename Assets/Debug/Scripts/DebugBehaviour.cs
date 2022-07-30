using Game.Scripts.Runtime.Core.Infrastructure.Game.Services;
using UnityEngine;

namespace LunacyDebug.Debug.Scripts
{
    public class DebugBehaviour : MonoBehaviourService
    {
        [SerializeField] private bool enableUnityConsole;
        
        private void Awake()
        {
            UnityEngine.Debug.developerConsoleVisible = enableUnityConsole;
        }
    }
}