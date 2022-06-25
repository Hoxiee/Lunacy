using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Lunacy.Core.Systems.PostProcessor
{
    public sealed class PostProcessingWorker
    {
        private readonly Volume _volume;

        public PostProcessingWorker(Volume volume)
        {
            _volume = volume;
        }

        public void DoProcess<TComponent>(Action<TComponent> action) where TComponent : VolumeComponent
        {
            var isSuccess = _volume.profile.TryGet<TComponent>(out var component);

            if (!isSuccess) return;
            
            action.Invoke(component);
        }
    }
}