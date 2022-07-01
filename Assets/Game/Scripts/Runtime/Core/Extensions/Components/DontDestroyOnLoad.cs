using UnityEngine;

namespace Game.Scripts.Runtime.Core.Extensions.Components
{
    [AddComponentMenu("Lunacy/Components/DontDestroyOnLoad")]
    public sealed class DontDestroyOnLoad : MonoBehaviour
    {
        private void Awake()
        {
            transform.SetParent(null);
            DontDestroyOnLoad(gameObject);
        }
    }
}