using Lunacy.Runtime.Core.Infrastructure.Game.Services;
using UnityEngine;

namespace LunacyDebug
{
    public class DebugBehaviour : MonoBehaviourService
    {
        [SerializeField] private bool enableUnityConsole;
        
        private void Awake()
        {
            Debug.developerConsoleVisible = enableUnityConsole;
        }
    }
}