using System.ComponentModel;

namespace Debug.Scripts.SROptions
{
    public class DbgWindows
    {
        public static readonly DbgWindows Instance = new();
        
        [Category("Debug Windows")]
        public void ShowMenu()
        {
            UnityEngine.Debug.Log("AAA");
        }
    }
}