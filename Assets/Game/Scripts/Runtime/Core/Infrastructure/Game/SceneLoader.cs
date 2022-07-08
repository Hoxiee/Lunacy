using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine.SceneManagement;

namespace Game.Scripts.Runtime.Core.Infrastructure.Game
{
    public sealed class SceneLoader
    {
        public void LoadScene(string name, bool validateSceneName = true, float delay = 1f, Action<Scene> onLoaded = null)
        {
            if (validateSceneName && SceneManager.GetActiveScene().name == name) return;

            SceneManager.LoadScene(name);
            
            onLoaded?.Invoke(SceneManager.GetSceneByName(name));
        }
        
        public async void LoadSceneAsync(string name, bool validateSceneName = true, float delay = 1f, Action<Scene> onLoaded = null)
        {
            await LoadSceneTask(name, validateSceneName, delay, onLoaded);
        }
        
        private async UniTask LoadSceneTask(string name, bool validateSceneName, float delay = 1f, Action<Scene> onLoaded = null)
        {
            if (validateSceneName && SceneManager.GetActiveScene().name == name)
            {
                await UniTask.Yield(new CancellationToken());
            }

            var loadOperation = SceneManager.LoadSceneAsync(name);

            loadOperation.allowSceneActivation = false;

            await UniTask.Delay((int) (delay * 1000f));

            loadOperation.allowSceneActivation = true;

            while (!loadOperation.isDone)
                await UniTask.Yield();

            onLoaded?.Invoke(SceneManager.GetSceneByName(name));
        }
    }
}