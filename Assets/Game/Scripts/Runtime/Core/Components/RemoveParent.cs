using UnityEngine;

namespace Lunacy.Core.Components
{
    [AddComponentMenu("Lunacy/Components/RemoveParent")]
    public sealed class RemoveParent : MonoBehaviour
    {
        private void Awake()
        {
            transform.SetParent(null);
        }
    }
}