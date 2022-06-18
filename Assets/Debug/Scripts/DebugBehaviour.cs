using Kato.Components.Singleton;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

namespace Debug.Scripts
{
    public class DebugBehaviour : UnitySingleton<DebugBehaviour>
    {
        [SerializeField] private GameObject _uiComponent;

        public Canvas DebugCanvas { get; private set; }

        private void Awake()
        {
            if (HasInstance) return;
            
            DebugCanvas ??= GetComponentInChildren<Canvas>();

            SceneManager.activeSceneChanged += delegate { InstantiateUIComponentIfNotExists(); };
        }

        private void InstantiateUIComponentIfNotExists()
        {
            if (EventSystem.current == null)
            {
                Instantiate(_uiComponent);
            }
        }
    }
}