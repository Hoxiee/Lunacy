using Lunacy.Core.Systems.Module;
using UnityEngine;

namespace Lunacy.Gameplay.Units.Player.Characters
{
    public abstract class CharacterModule : MonoBehaviour, IModule
    {
        public abstract void Init();
    }
}