using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Zenject;

namespace Lunacy.Runtime.Core.Systems.MenuManagement.Components
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Button))]
    [AddComponentMenu("Kato/UI/Menu/Components/Back Button", 38)]
    public sealed class ButtonMenuBack : MonoBehaviour
    {
        [SerializeField] private bool _activeInput;
        [SerializeField] private InputAction _inputBack;
        [Space]
        [SerializeField] private Menu _defaultMenu;

        private MenuViewer _menuViewer;

        public bool ActiveInput
        {
            set
            {
                _activeInput = value;
                if (_activeInput) _inputBack.Enable();
                else _inputBack.Disable();
            }
        }

        [Inject]
        public void Construct(MenuViewer menuViewer)
        {
            _menuViewer = menuViewer;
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
            if (_menuViewer == null) return;

            ActiveInput = true;
        }

        private void OnDisable()
        {
            ActiveInput = false;
        }

        private void Back()
        {
            if (_menuViewer == null) return;
            
            if (!_menuViewer.HasLast)
            {
                _menuViewer.ShowStartingMenu();
                return;
            }
                
            _menuViewer.ShowLast();
        }
    }
}