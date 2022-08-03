using UnityEngine;
using UnityEngine.UI;

namespace LunacyDebug.Debug.Scripts.Components.Windows.Base
{
    [RequireComponent(typeof(Button))]
    public sealed class DWinCloseButton : MonoBehaviour
    {
        private Button _button;
        
        private void Awake()
        {
            _button = GetComponent<Button>();
        }
        
        private void Start()
        {
            _button.onClick.AddListener(() =>
            {
                GetComponentInParent<DebugWindow>().Close();
            });
        }
    }
}