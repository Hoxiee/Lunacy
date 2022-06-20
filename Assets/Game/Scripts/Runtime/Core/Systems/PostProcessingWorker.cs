using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Lunacy.Core.Systems
{
    [RequireComponent(typeof(Volume))]
    public sealed class PostProcessingWorker : MonoBehaviour
    {
        private Volume _volume;

        private void Awake()
        {
            _volume = GetComponent<Volume>();
        }

        public void DoProcess<TComponent>(Action<TComponent> action)
            where TComponent : VolumeComponent
        {
            var isSuccess = _volume.profile.TryGet<TComponent>(out var component);

            if (!isSuccess) return;
            
            action.Invoke(component);
        }
    }
}