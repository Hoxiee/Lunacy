using DG.Tweening;
using UnityEngine;

namespace Kato.DialogManagement
{
    public sealed class DialogViewer : MonoBehaviour
    {
        [SerializeField] private Dialog _dialogPrefab;
        [SerializeField] private Canvas _canvas;

        private Dialog _cachedDialog;

        public void ShowDialog(Dialog.DialogData data)
        {
            if (_cachedDialog != null)
            {
                Destroy(_cachedDialog.gameObject);
            }

            _cachedDialog = Instantiate(_dialogPrefab, _canvas.transform);
            _cachedDialog.Init(data);

            _cachedDialog.transform.localScale = Vector3.zero;
            _cachedDialog.transform.DOScale(Vector3.one, 0.2f);
        }

        public void CloseDialog()
        {
            Destroy(_cachedDialog.gameObject);
        }
    }
}