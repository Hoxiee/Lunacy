using System;
using UnityEngine.Rendering;

namespace Game.Scripts.Runtime.Core.Systems.PostProcessor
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