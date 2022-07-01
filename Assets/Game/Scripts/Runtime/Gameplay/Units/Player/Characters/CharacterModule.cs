using Game.Scripts.Runtime.Core.Systems.ModuleResolver;
using UnityEngine;

namespace Game.Scripts.Runtime.Gameplay.Units.Player.Characters
{
    public abstract class CharacterModule : MonoBehaviour, IModule
    {
        public abstract void Init();
    }
}