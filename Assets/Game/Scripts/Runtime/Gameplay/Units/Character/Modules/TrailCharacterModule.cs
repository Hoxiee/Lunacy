using Kato.ShadowTrail;
using UnityEngine;

namespace Game.Scripts.Runtime.Gameplay.Units.Character.Modules
{
    [RequireComponent(typeof(ShadowTrail))]
    public sealed class TrailCharacterModule : CharacterModule
    {
        internal ShadowTrail Trail { get; private set; }

        public override void Init()
        {
            Trail = GetComponent<ShadowTrail>();
        }

        public void EnableTrail()
        {
            Trail.Emitting = true;
        }

        public void DisableTrail()
        {
            Trail.Emitting = false;
        }
    }
}