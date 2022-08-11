using UnityEngine;
using Zenject;

namespace Game.Scripts.Runtime.Core.Extensions
{
    public static class ZenjectExtensions
    {
        public static void SelfInject(this MonoBehaviour monoBehaviour)
        {
            Object.FindObjectOfType<SceneContext>().Container.InjectGameObject(monoBehaviour.gameObject);
        }
    }
}