using UnityEngine;

namespace Game.Scripts.Runtime.Core.Extensions.Components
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