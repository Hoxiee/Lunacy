using UnityEngine;

namespace Debug.Scripts.SROptions
{
    // ReSharper disable once InconsistentNaming
    public class SROptionsInitiator : MonoBehaviour
    {
        private void Awake()
        {
            transform.SetParent(null);
        }

        private void Start()
        {
            SRDebug.Instance.AddOptionContainer(DbgWindows.Instance);
        }
    }
}