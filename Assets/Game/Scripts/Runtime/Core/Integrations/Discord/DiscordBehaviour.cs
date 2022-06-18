using System;
using Discord;
using Kato.Components.Singleton;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Lunacy.Core.Integrations.Discord
{
    [DisallowMultipleComponent]
    public sealed class DiscordBehaviour : UnitySingleton<DiscordBehaviour>
    {
#if UNITY_STANDALONE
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

        private void Start()
        {
            _timeStart = DateTimeOffset.Now.ToUnixTimeSeconds();

            GameSettings.DiscordRPUpdated += OnDiscordStatusUpdated;
        }

        private void OnDestroy()
        {
            GameSettings.DiscordRPUpdated -= OnDiscordStatusUpdated;

            _discord?.Dispose();
        }

        public static void SetState(string value)
        {
            Instance._state = value;
            
            Instance.UpdateActivity();
        }

        public static void SetDetails(string value)
        {
            Instance._details = value;
            
            Instance.UpdateActivity();
        }

        private void CreateClient()
        {
            try
            {
                Instance._discord = new global::Discord.Discord(long.Parse(Instance._clientID), (ulong) CreateFlags.NoRequireDiscord);
                
                Instance._activityManager = Instance._discord.GetActivityManager();
                Instance._lobbyManager = Instance._discord.GetLobbyManager();
                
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
                State = Instance._state,
                Details = Instance._details,
                Party =
                {
                    Id = "Test Party",
                    Size =
                    {
                        CurrentSize = Instance._party,
                        MaxSize = Instance._partySize
                    }
                },
                Secrets =
                {
                    Join = "Test Join",
                    Match = "Test Match"
                },
                Assets =
                {
                    LargeImage = Instance._largeImage,
                    LargeText = "Lunacy",
                    SmallImage = Instance._smallImage,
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
                Instance._discord.RunCallbacks();
            }
            catch
            {
                Instance.Invoke(nameof(CreateClient), Instance._discordCheckRate);
            }
        }

        private static void OnDiscordStatusUpdated(bool enabled)
        {
            if (enabled)
            {
                Instance.InvokeRepeating(nameof(DiscordRun), 0, Instance._repeatRate);
            }
            else
            {
                Instance.CancelInvoke(nameof(DiscordRun));
                
                if (Instance._discord == null) return;
                
                Instance._discord.Dispose();
                Instance._discord = null;
            }
        }
#else
        private void Awake()
        {
            Destroy(gameObject);
        }
#endif
    }
}