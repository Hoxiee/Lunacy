using UnityEngine;
using Zenject;

namespace Lunacy.Runtime.Core.Extensions
{
    public static class ZenjectExtensions
    {
        public static void SelfInject(this MonoBehaviour monoBehaviour)
        {
            Object.FindObjectOfType<SceneContext>().Container.InjectGameObject(monoBehaviour.gameObject);
        }
    }
}