#if UNITY_STANDALONE
using System;
using Discord;
using Lunacy.Runtime.Core.Infrastructure.Game.Services;
using Sirenix.OdinInspector;
using UnityEngine;
using Zenject;

namespace Lunacy.Runtime.Core.Services.Discord
{
    [DisallowMultipleComponent]
    public sealed class DiscordRP : MonoBehaviourService
    {
        [FoldoutGroup("GENERAL"), SerializeField] private string _state;
        [FoldoutGroup("GENERAL"), SerializeField] private string _details;
        [FoldoutGroup("GENERAL"), SerializeField] private string _largeImage;
        [FoldoutGroup("GENERAL"), SerializeField] private string _smallImage;

        [FoldoutGroup("LOBBY"), SerializeField] private int _party;
        [FoldoutGroup("LOBBY"), SerializeField] private int _partySize;

        [FoldoutGroup("CONFIG"), SerializeField] private float _repeatRate = 1;
        [FoldoutGroup("CONFIG"), SerializeField] private float _discordCheckRate = 2;

        [FoldoutGroup("DISCORD"), SerializeField] private string _clientID = "931459073143103538";

        private long _timeStart;

        private global::Discord.Discord _discord;
        private ActivityManager _activityManager;
        private LobbyManager _lobbyManager;

        private Lobby _lobby;

        private Settings.GameSettings _gameSettings;
        
        [Inject]
        public void Construct(Settings.GameSettings settings)
        {
            _gameSettings = settings;
        }

        private void Awake()
        {
            _timeStart = DateTimeOffset.Now.ToUnixTimeSeconds();
            
            ToggleRichPresence(_gameSettings.Network.DiscordRP.Value);
        }
        
        private void OnDestroy()
        {
            _discord?.Dispose();
        }

        private void OnEnable()
        {
            _gameSettings.Network.DiscordRP.OnValueChanged += ToggleRichPresence;
        }

        private void OnDisable()
        {
            _gameSettings.Network.DiscordRP.OnValueChanged -= ToggleRichPresence;
        }

        public void SetState(string value)
        {
            _state = value;
            
            UpdateActivity();
        }

        public void SetDetails(string value)
        {
            _details = value;
            
            UpdateActivity();
        }
        
        private void ToggleRichPresence(bool active)
        {
            if (active)
            {
                InvokeRepeating(nameof(DiscordRun), 0, _repeatRate);
            }
            else
            {
                CancelInvoke(nameof(DiscordRun));
                
                if (_discord == null) return;
                
                _discord.Dispose();
                _discord = null;
            }
        }

        private void TryCreateClient()
        {
            try
            {
                _discord = new global::Discord.Discord(long.Parse(_clientID), (ulong) CreateFlags.NoRequireDiscord);
                
                _activityManager = _discord.GetActivityManager();
                _lobbyManager = _discord.GetLobbyManager();
                
                UpdateActivity();
            }
            catch
            {
                // ignored
            }
        }

        private void UpdateActivity()
        {
            var activity = new Activity
            {
                State = _state,
                Details = _details,
                Party =
                {
                    Id = "Test Party",
                    Size =
                    {
                        CurrentSize = _party,
                        MaxSize = _partySize
                    }
                },
                Secrets =
                {
                    Join = "Test Join",
                    Match = "Test Match"
                },
                Assets =
                {
                    LargeImage = _largeImage,
                    LargeText = "Lunacy",
                    SmallImage = _smallImage,
                    SmallText = ""
                },
                Timestamps =
                {
                    Start = _timeStart
                },
                Instance = true
            };
            
            _activityManager.UpdateActivity(activity, result => {});
        }

        private void DiscordRun()
        {
            try
            {
                _discord.RunCallbacks();
            }
            catch
            {
                Invoke(nameof(TryCreateClient), _discordCheckRate);
            }
        }
    }
}
#endif