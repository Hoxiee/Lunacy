using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Kato.MenuManagement.UI
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Button))]
    public class ButtonMenuBack : MonoBehaviour
    {
        [SerializeField] private bool _activeInput;
        [SerializeField] private InputAction _inputBack;

        public bool ActiveInput
        {
            get => _activeInput;
            set
            {
                _activeInput = value;
                if (_activeInput) _inputBack.Enable();
                else _inputBack.Disable();
            }
        }

        private void Awake()
        {
            var button = GetComponent<Button>();
            
            button.onClick.AddListener(Back);

            if (_inputBack != null)
            {
                _inputBack.performed += delegate { Back(); };
            }
        }

        private void OnEnable()
        {
            ActiveInput = true;
        }

        private void OnDisable()
        {
            ActiveInput = false;
        }

        private static void Back()
        {
            if (MenuManager.HasOnScene)
            {
                MenuManager.ShowLast();
            }
        }
    }
}