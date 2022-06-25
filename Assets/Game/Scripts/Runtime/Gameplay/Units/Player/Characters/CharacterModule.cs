using Lunacy.Core.Systems.PostProcessor.ModuleResolver;
using UnityEngine;

namespace Lunacy.Gameplay.Units.Player.Characters
{
    public abstract class CharacterModule : MonoBehaviour, IModule
    {
        public abstract void Init();
    }
}