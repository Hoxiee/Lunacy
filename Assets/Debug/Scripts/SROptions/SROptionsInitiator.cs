using UnityEngine;

namespace Debug.Scripts.SROptions
{
    // ReSharper disable once InconsistentNaming
    public class SROptionsInitiator : MonoBehaviour
    {
        private void Start()
        {
            transform.SetParent(null);
            
            SRDebug.Instance.AddOptionContainer(DbgWindows.Instance);
        }
    }
}