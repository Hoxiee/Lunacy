using UnityEngine;
using Zenject;

namespace Game.Scripts.Runtime.Installers
{
    public sealed class BootstrapPrefabsInstaller : MonoInstaller
    {
        [SerializeField] private GameObject[] _prefabsToInstantiating;
        
        private void Awake()
        {
            InstantiatePrefabs();
        }

        private void InstantiatePrefabs()
        {
            foreach (var prefab in _prefabsToInstantiating)
            {
                Container.InstantiatePrefab(prefab);
            }
        }
    }
}