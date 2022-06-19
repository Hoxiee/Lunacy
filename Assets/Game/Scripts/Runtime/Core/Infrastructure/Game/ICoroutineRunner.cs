using System.Collections;
using UnityEngine;

namespace Lunacy.Core.Infrastructure.Game
{
    public interface ICoroutineRunner
    {
        Coroutine StartCoroutine(IEnumerator coroutine);
        void StopCoroutine(Coroutine logicLoop);
    }
}