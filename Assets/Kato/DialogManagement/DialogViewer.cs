using DG.Tweening;
using UnityEngine;
using Zenject;

namespace Kato.DialogManagement
{
    public sealed class DialogViewer : MonoBehaviour
    {
        [SerializeField] private Dialog _dialogPrefab;

        private Dialog _cachedDialog;
        private Factory _factory;
        
        [Inject]
        public void Construct(Factory factory)
        {
            _factory = factory;
        }

        public void ShowDialog(Dialog.DialogData data)
        {
            if (_cachedDialog != null)
            {
                Destroy(_cachedDialog.gameObject);
            }

            _cachedDialog = _factory.Create(_dialogPrefab, data);

            _cachedDialog.transform.localScale = Vector3.zero;
            _cachedDialog.transform.DOScale(Vector3.one, 0.2f);
        }

        public void CloseDialog()
        {
            Destroy(_cachedDialog.gameObject);
        }

        // ReSharper disable once ClassNeverInstantiated.Global
        public sealed class Factory
        {
            private readonly Canvas _canvas;

            public Factory(Canvas canvas)
            {
                _canvas = canvas;
            }
            
            public Dialog Create(Dialog dialogPrefab, Dialog.DialogData data)
            {
                var dialog =  Instantiate(dialogPrefab, _canvas.transform);

                dialog.Init(data);
                
                return dialog;
            }
        }
    }
}