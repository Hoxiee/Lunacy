using UnityEngine;

namespace Lunacy.Runtime.Core.Utility.Components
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