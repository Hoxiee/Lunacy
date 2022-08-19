using DG.Tweening;
using Lunacy.Runtime.UI.Base.Markers;
using UnityEngine;

namespace Lunacy.Runtime.Core.Systems.DialogManagement
{
    public sealed class DialogViewer : MonoBehaviour
    {
        [SerializeField] private Dialog _dialogPrefab;

        private Dialog _cachedDialog;
        
        public void ShowDialog(DialogBuilder builder)
        {
            if (_cachedDialog != null)
            {
                Destroy(_cachedDialog.gameObject);
            }

            _cachedDialog = builder.Build(_dialogPrefab, FindObjectOfType<CanvasMarkerDialog>().GetComponent<Canvas>());

            _cachedDialog.transform.localScale = Vector3.zero;
            _cachedDialog.transform.DOScale(Vector3.one, 0.2f);
        }

        public void CloseDialog()
        {
            Destroy(_cachedDialog.gameObject);
        }
    }
}