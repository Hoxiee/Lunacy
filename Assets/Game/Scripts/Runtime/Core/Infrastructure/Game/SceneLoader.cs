using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Lunacy.Core.Infrastructure.Game
{
    public sealed class SceneLoader
    {
        private readonly ICoroutineRunner _coroutineRunner;

        public SceneLoader(ICoroutineRunner coroutineRunner)
        {
            _coroutineRunner = coroutineRunner;
        }
        
        public void LoadScene(string name, bool validateSceneName = true, Action onLoaded = null)
        {
            _coroutineRunner.StartCoroutine(LoadSceneCoroutine(name, validateSceneName, onLoaded));
        }

        private IEnumerator LoadSceneCoroutine(string name, bool validateSceneName, Action onLoaded = null)
        {
            if (validateSceneName && SceneManager.GetActiveScene().name == name)
            {
                onLoaded?.Invoke();
                yield break;
            }

            var loadOperation = SceneManager.LoadSceneAsync(name);
            loadOperation.allowSceneActivation = false;

            yield return new WaitForSeconds(1f);
            loadOperation.allowSceneActivation = true;

            while (!loadOperation.isDone)
                yield return null;

            onLoaded?.Invoke();
        }
    }
}