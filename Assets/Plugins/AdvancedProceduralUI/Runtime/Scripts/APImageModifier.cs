using UnityEngine;
using UnityEngine.UI;

namespace Kato.AdvancedProceduralUI
{
	[DisallowMultipleComponent]
    public abstract class APImageModifier : MonoBehaviour
    {
        private Graphic _graphic;
        
        protected Graphic Graphic => _graphic ??= GetComponent<Graphic>();
        
        public abstract Vector4 Calculate(Rect imageRect);
    }
}