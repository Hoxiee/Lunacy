using System.IO;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Debug.Scripts.Components.Drawers
{
    public sealed class DDrawerSceneSwitcher : DebugDrawer
    {
        [FoldoutGroup("Components")] [SerializeField] private RectTransform _content;
        [FoldoutGroup("Components")] [SerializeField] private Button _buttonPrefab;

        public override void Init()
        {
            InstantiateButtons();
        }

        public void ManualButtonsUpdate()
        {
            DestroyButtons();
            InstantiateButtons();
        }

        private void InstantiateButtons()
        {
            for (var i = 0; i < SceneManager.sceneCountInBuildSettings; i++)
            {
                var sceneButton = Instantiate(_buttonPrefab, _content.transform);
                sceneButton.gameObject.SetActive(true);

                var sceneName = Path.GetFileNameWithoutExtension(SceneUtility.GetScenePathByBuildIndex(i));

                sceneButton.GetComponentInChildren<TextMeshProUGUI>().SetText(sceneName);

                sceneButton.onClick.AddListener(() =>
                {
                    if (SceneManager.GetActiveScene().name != sceneName)
                    {
                        SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
                    }
                });
            }
        }

        private void DestroyButtons()
        {
            var buttons = _content.GetComponentsInChildren<Button>();
            
            if (buttons == null) return;
            
            foreach (var button in buttons)
            {
                Destroy(button.gameObject);
            }
        }
    }
}