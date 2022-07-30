using FishNet;
using FishNet.Transporting;
using Game.Scripts.Runtime.Core.Infrastructure.Game;
using Game.Scripts.Runtime.Core.Network;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace LunacyDebug.Debug.Scripts.Components.Windows
{
    public class DWindowNetworkConnector : DebugWindow
    {
        [FoldoutGroup("Components")] [SerializeField] private TMP_InputField _ipInput;
        [FoldoutGroup("Components")] [SerializeField] private TMP_InputField _portInput;
        [FoldoutGroup("Buttons")] [SerializeField] private Button _serverButton;
        [FoldoutGroup("Buttons")] [SerializeField] private Button _hostButton;
        [FoldoutGroup("Buttons")] [SerializeField] private Button _clientButton;
        [FoldoutGroup("Buttons")] [SerializeField] private Button _stopButton;
    
        private GameRunner _gameRunner;
        private ConnectionProvider _connectionProvider;

        [Inject]
        public void Construct(GameRunner gameRunner, ConnectionProvider connectionProvider)
        {
            _gameRunner = gameRunner;
            _connectionProvider = connectionProvider;
        }
    
        protected override void Init()
        {
            _serverButton.onClick.AddListener(Button_Server);
            _hostButton.onClick.AddListener(Button_Host);
            _clientButton.onClick.AddListener(Button_Client);
            _stopButton.onClick.AddListener(Button_Stop);
        
            SetupButtons(false);
        }
    
        public void Button_Server()
        {
            InstanceFinder.ServerManager.OnServerConnectionState += OnConnection;
        
            if (string.IsNullOrEmpty(_ipInput.text)) _connectionProvider.StartServer(_ipInput.text);
            else _connectionProvider.StartServer();
        }
    
        public void Button_Host()
        {
            InstanceFinder.ClientManager.OnClientConnectionState += OnConnection;

            _connectionProvider.StartHost();
        }
    
        public void Button_Client()
        {
            InstanceFinder.ClientManager.OnClientConnectionState += OnConnection;
        
            _connectionProvider.StartClient(
                string.IsNullOrEmpty(_ipInput.text) ? "localhost" : _ipInput.text,
                string.IsNullOrEmpty(_portInput.text) ? (ushort)0 : ushort.Parse(_portInput.text));
        }
    
        public void Button_Stop()
        {
            if (InstanceFinder.NetworkManager.IsServerOnly)        _connectionProvider.StopServer();
            else if (InstanceFinder.NetworkManager.IsClientOnly)   _connectionProvider.StopClient();
            else if (InstanceFinder.NetworkManager.IsHost)         _connectionProvider.StopHost();
        }
        
        private void OnApplicationQuit()
        {
            InstanceFinder.ServerManager.OnServerConnectionState -= OnConnection;
            InstanceFinder.ClientManager.OnClientConnectionState -= OnConnection;
        }
        
        private void OnConnection(ClientConnectionStateArgs state) => OnConnection(state.ConnectionState);
        private void OnConnection(ServerConnectionStateArgs state) => OnConnection(state.ConnectionState);
    
        private void OnConnection(LocalConnectionState state)
        {
            switch (state)
            {
                case LocalConnectionState.Starting:
                {
                    SetButtonsInteraction(false);
                
                    break;
                }
                case LocalConnectionState.Started:
                {
                    _gameRunner.RequestState(_gameRunner.LobbyState);
                    SetupButtons(true);
                
                    break;
                }
                case LocalConnectionState.Stopping:
                {
                    _gameRunner.RequestState(_gameRunner.MainMenuState);
                    break;
                }
                case LocalConnectionState.Stopped:
                {
                    InstanceFinder.ServerManager.OnServerConnectionState -= OnConnection;
                    InstanceFinder.ClientManager.OnClientConnectionState -= OnConnection;
                    SetButtonsInteraction(true);
                    SetupButtons(false);
                
                    break;
                }
            }
        }
    
        private void SetupButtons(bool isStop)
        {
            _stopButton.gameObject.SetActive(isStop);
        
            _hostButton.gameObject.SetActive(!isStop);
            _serverButton.gameObject.SetActive(!isStop);
            _clientButton.gameObject.SetActive(!isStop);
        }
    
        private void SetButtonsInteraction(bool interactable)
        {
            _hostButton.interactable = interactable;
            _serverButton.interactable = interactable;
            _clientButton.interactable = interactable;
        }
    }
}
