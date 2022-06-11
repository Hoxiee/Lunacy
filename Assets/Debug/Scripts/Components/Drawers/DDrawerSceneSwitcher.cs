using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Debug.Scripts.Components.Drawers
{
    public sealed class DDrawerSceneSwitcher : DebugDrawer
    {
        [Header("Components")] [SerializeField]
        private RectTransform _content;

        [SerializeField] private Button _buttonPrefab;

        public override void Initial()
        {
            ManualButtonsUpdate();
        }

        public void ManualButtonsUpdate()
        {
            DestroyButtons();
            InstantiateButtons();
        }

        private void InstantiateButtons()
        {
            for (var i = 0; i < SceneManager.sceneCount; i++)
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
            foreach (var button in _content.GetComponentsInChildren<Button>())
            {
                Destroy(button.gameObject);
            }
        }
    }
}