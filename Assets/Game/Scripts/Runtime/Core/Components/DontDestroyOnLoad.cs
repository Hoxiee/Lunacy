using UnityEngine;

namespace Lunacy.Core.Components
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