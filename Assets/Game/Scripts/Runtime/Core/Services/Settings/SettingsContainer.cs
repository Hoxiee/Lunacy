using UnityEngine;

namespace Lunacy.Runtime.Core.Services.Settings
{
    [DisallowMultipleComponent]
    public abstract class SettingsContainer : MonoBehaviour
    {
        public abstract void Load();
        public abstract void Save();
    }
}