using System;
using System.Text;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Lunacy.Runtime.Core.Systems.DialogManagement
{
    public sealed class DialogBuilder
    {
        public static Color ColorNormal => new Color32(254, 224, 188, 255);
        public static Color ColorConfirm => new Color32(219, 254, 188, 255);
        public static Color ColorCancel => new Color32(254, 198, 188, 255);
        
        private Dialog.DialogData _data;
        
        public Dialog Build(Dialog dialogPrefab, Canvas canvas)
        {
            var dialog = Object.Instantiate(dialogPrefab, canvas.transform);
            
            dialog.Init(_data);

            return dialog;
        }
        
        public DialogBuilder SetSize(Vector2 size)
        {
            _data.DialogSize = size;

            return this;
        }
        
        public DialogBuilder SetSize(float width, float height)
        {
            _data.DialogSize = new Vector2(width, height);

            return this;
        }
        
        public DialogBuilder SetHeader(string text)
        {
            _data.Header = text;
            
            return this;
        }

        public DialogBuilder SetHeader(StringBuilder builder)
        {
            _data.Header = builder.ToString();

            return this;
        }

        public DialogBuilder SetMessage(string text)
        {
            _data.Message = text;
            
            return this;
        }

        public DialogBuilder SetMessage(StringBuilder builder)
        {
            _data.Message = builder.ToString();
            
            return this;
        }

        public DialogBuilder SetSeparator(bool active)
        {
            _data.ShowSeparator = active;
            
            return this;
        }

        public DialogBuilder AddButton(string text, Action callback, Color color = default)
        {
            if (string.IsNullOrEmpty(text)) return this;
            if (callback == null) return this;
            
            if (color == default) color = ColorNormal;
            
            _data.AddButton(text, color, callback);
            
            return this;
        }
    }
}