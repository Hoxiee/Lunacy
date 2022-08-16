using UnityEngine;

namespace Lunacy.Runtime.Core.Services.Settings
{
    [DisallowMultipleComponent]
    public abstract class SettingsContainer : MonoBehaviour
    {
        public abstract void Load();
        public abstract void Save();

#if UNITY_EDITOR
        private void OnValidate()
        {
            var gameSettings = GetComponentInParent<GameSettings>();

            if (!gameSettings)
            {
                Debug.LogWarning("SettingsContainer must be a child of GameSettings");
            }
        }
#endif
    }
}