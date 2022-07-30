#if UNITY_EDITOR
using UnityEngine;

namespace Kato.AdvancedProceduralUI
{
    public sealed partial class APImage
    {
        public void Update()
        {
            if (!Application.isPlaying) UpdateGeometry();
        }
        
        protected override void Reset()
        {
            base.Reset();
            
            OnEnable();
        }

        protected override void OnValidate()
        {
            base.OnValidate();

            if (this._borderWidth < 0) this._borderWidth = 0;
            
            if (this._falloffDistance < 0) this._falloffDistance = 0;
        }
    }
}
#endif
