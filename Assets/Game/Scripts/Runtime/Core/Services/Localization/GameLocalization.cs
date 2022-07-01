using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Game.Scripts.Runtime.Core.Infrastructure.Game.Services;
using UnityEngine;
using YamlDotNet.Serialization;

#if ODIN_INSPECTOR
using Sirenix.OdinInspector;
#endif

namespace Game.Scripts.Runtime.Core.Services.Localization
{
    [DisallowMultipleComponent]
    [AddComponentMenu("Kato/Game/Localization/Game Localization", 36)]
    public sealed class GameLocalization : MonoBehaviourService
    {
        [SerializeField] private bool _enabled = true;
        [SerializeField] private bool _loadFromPlayerPrefs = true;
        [Space]
        [SerializeField] private string _defaultLanguage = "en";
        [SerializeField] private Language _currentLanguage;

        public List<Language> Languages { get; } = new();

        public string DefaultLanguage => _defaultLanguage;
        public Language CurrentLanguage
        {
            get => _currentLanguage;
            private set => _currentLanguage = value;
        }

        public Action LanguageUpdated;

        private void Awake()
        {
            if (_enabled == false) return;

            LoadLanguages(false);

            string language;
            if (_loadFromPlayerPrefs)
            {
                language = PlayerPrefs.GetString("language", DefaultLanguage);
                
                if (string.IsNullOrEmpty(Languages.Find(lang => lang.Code == language).Code))
                {
                    #if UNITY_DEBUG
                    Debug.LogError($"[LOCALIZATION] Language \"{language}\" not found");
                    #endif

                    language = DefaultLanguage;
                }
            }
            else
            {
                language = DefaultLanguage;
            }

            UpdateLanguage(language);
        }

        public void UpdateLanguage(string language)
        {
            language = language.ToLower();

            if (language == CurrentLanguage.Code) return;

            var languageIndex = Languages.Select(lang => lang.Code).Contains(language)
                ? Languages.FindIndex(lang => lang.Code == language)
                : Languages.FindIndex(lang => lang.Code == DefaultLanguage.ToLower());

            if (Languages == null) return;

            if (Languages[languageIndex].Keys.Count == 0)
            {
                var lang = Languages[languageIndex];
                lang.LoadKeys();
                Languages[languageIndex] = lang;
            }

            CurrentLanguage = Languages[languageIndex];

            PlayerPrefs.SetString("language", CurrentLanguage.Code);

            LanguageUpdated?.Invoke();
        }

        public List<string> GetLanguageNames()
        {
            return Languages.Select(lang => lang.Name).ToList();
        }

        public List<string> GetLanguageCodes()
        {
            return Languages.Select(lang => lang.Code).ToList();
        }

        public string GetStringByKey(string key)
        {
            if (string.IsNullOrEmpty(CurrentLanguage.Code) || CurrentLanguage.Keys == null) return null;
            
            var value = CurrentLanguage.Keys.ContainsKey(key)
                ? CurrentLanguage.GetString(key)
                : Languages.Find(lang => lang.Code == DefaultLanguage.ToLower()).GetString(key);

            return value;
        }

        private void LoadLanguages(bool loadKeys = true)
        {
            var path = Path.Combine(Application.streamingAssetsPath, "Localization");
            
            if (!Directory.Exists(path)) return;
            
            foreach (var langFile in new DirectoryInfo(path)
                .GetFiles("*.yaml"))
            {
                var lang = LoadLanguage(langFile, loadKeys);

                if (string.IsNullOrEmpty(lang.Code) == false && lang.Keys != null)
                {
                    Languages.Add(lang);
                }
            }
        }

        private Language LoadLanguage(FileSystemInfo langFile, bool loadKeys = true)
        {
            var loadedLanguage = new Language(Path.GetFileNameWithoutExtension(langFile.Name), langFile.FullName);
            
            if (loadKeys || loadedLanguage.Code == CurrentLanguage.Code || loadedLanguage.Code == DefaultLanguage.ToLower())
            {
                loadedLanguage.LoadKeys();
            }
            loadedLanguage.LoadName();

            return loadedLanguage;
        }

        [Serializable]
        public struct Language
        {
#if ODIN_INSPECTOR
            [field: ShowInInspector, ReadOnly] public string Code { get; private set; }
            [field: ShowInInspector, ReadOnly] public string Name { get; private set; }
#else
            [field: SerializeField] public string Code { get; private set; }
            [field: SerializeField] public string Name { get; private set; }
#endif

            public Dictionary<string, string> Keys { get; private set; }

            private readonly string _languageFile;

            public Language(string code, string languageFile)
            {
                Code = code;
                Name = string.Empty;
                Keys = new Dictionary<string, string>();

                _languageFile = languageFile;
            }

            public void LoadName()
            {
                if (string.IsNullOrEmpty(_languageFile)) return;

                Name = Regex.Match(File.ReadLines(_languageFile).First(), @"^#+[ ]*([^\s].+?)\s*$").Groups[1].Value;

                if (string.IsNullOrEmpty(Name))
                {
                    Name = Code;
                }
            }

            public void LoadKeys()
            {
                if (string.IsNullOrEmpty(_languageFile)) return;

                using var reader = new StreamReader(_languageFile);

                Keys = new DeserializerBuilder()
                    .IgnoreUnmatchedProperties()
                    .Build()
                    .Deserialize<Dictionary<string, string>>(reader);
            }

            public string GetString(string key)
            {
                var value = Keys != null
                    ? Keys.ContainsKey(key)
                        ? Keys[key]
                        : null
                    : null;

                #if UNITY_DEBUG
                if (string.IsNullOrEmpty(value))
                {
                    Debug.LogWarning($"[LOCALIZATION][{Code}] Key <color=yellow>{key}</color> cannot exists");
                }
                #endif

                return value;
            }
        }
    }
}