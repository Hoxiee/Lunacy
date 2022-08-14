using Lunacy.Runtime.Core.Systems.ModuleResolver;
using UnityEngine;

namespace Lunacy.Runtime.Gameplay.Entities.Units.Character
{
    public abstract class CharacterModule : MonoBehaviour, IModule
    {
        public abstract void Init();
    }
}