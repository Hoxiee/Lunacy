using UnityEngine;

namespace Kato.Components.Singleton
{
    public class UnitySingleton<TSingleton> : MonoBehaviour where TSingleton : MonoBehaviour
    {
        public static TSingleton Instance => GetInstance(false);
        public static TSingleton InstanceNullable => GetInstance(true);
        public static bool HasInstance => InstanceNullable != null;

        private static TSingleton _instance;

        private void Awake()
        {
            if (HasInstance) Destroy(gameObject);
        }

        private static TSingleton GetInstance(bool canBeNull)
        {
            if (_instance != null) return _instance;

            var allInstances = FindObjectsOfType<TSingleton>();
            var instance = allInstances.Length > 0
                ? allInstances[0]
                : CreateInstance(canBeNull);

            if (instance == null) return null;

            if (allInstances.Length > 1)
            {
                Debug.LogError($"The number of {typeof(TSingleton).Name} on the scene is greater than one!");
            }

            for (var i = 1; i < allInstances.Length; i++)
            {
                Destroy(allInstances[i]);
            }

            _instance = instance;

            var container = FindObjectOfType<SingletonContainer>();

            if (container != null)
            {
                _instance.transform.SetParent(container.transform);
            }
            else
            {
                _instance.transform.SetParent(null);
                DontDestroyOnLoad(_instance.gameObject);
            }

            _instance.name = $"[Singleton] {_instance.name}";

            return _instance;
        }

        private static TSingleton CreateInstance(bool canBeNull)
        {
            return canBeNull
                ? null
                : new GameObject($"{typeof(TSingleton).Name}").AddComponent<TSingleton>();
        }
    }
}