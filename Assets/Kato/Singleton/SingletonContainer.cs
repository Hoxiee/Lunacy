using UnityEngine;

namespace Kato.Components.Singleton
{
    [DisallowMultipleComponent]
    public sealed class SingletonContainer : MonoBehaviour
    {
        private SingletonContainer _instance;
        
        private void Awake()
        {
            if (_instance != null)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;

            transform.SetParent(null);
            DontDestroyOnLoad(gameObject);
        }
    }
}