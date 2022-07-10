using FishNet.Managing;
using FishNet.Managing.Scened;
using FishNet.Transporting;
using FishNet.Transporting.Multipass;
using FishNet.Transporting.Tugboat;
using Game.Scripts.Runtime.Core.Infrastructure.Game.Services;
using SceneManager = UnityEngine.SceneManagement.SceneManager;

namespace Game.Scripts.Runtime.Core.Network
{
    public sealed class ConnectionProvider : Service
    {
        private const string OnlineSceneName = "LobbyScene";
        private const string OfflineSceneName = "MainMenuScene";
        
        private readonly NetworkManager _networkManager;
        
        public ConnectionProvider(NetworkManager networkManager)
        {
            _networkManager = networkManager;
        }
        
        public bool StartHost()
        {
            return StartHost<Tugboat>();
        }
        
        public bool StartHost<T>() where T: Transport
        {
            var multipass = GetMultipass();
            
            if (multipass == null) return false;
            
            // multipass.StartConnection(true, multipass.GetTransport<T>().Index);
            
            if (!StartServer()) return false;
            if (!StartClient<T>()) return false;
            
            _networkManager.ServerManager.OnServerConnectionState += ServerCallback;
            _networkManager.ClientManager.OnClientConnectionState += ClientCallback;
            
            return true;
        }
        
        public bool StartServer(string address = null, IPAddressType addressType = IPAddressType.IPv4)
        {
            var multipass = GetMultipass();
            
            if (multipass == null) return false;
            
            if (address != null)
            {
                multipass.SetServerBindAddress(address, addressType);
            }
            
            _networkManager.ServerManager.OnServerConnectionState += ServerCallback;
            
            if (multipass.StartConnection(true)) return true;
            
            _networkManager.ServerManager.OnServerConnectionState -= ServerCallback;
            
            return false;
        }
        
        public bool StartClient(string address = null, ushort port = 0)
        {
            return StartClient<Tugboat>(address, port);
        }
        
        public bool StartClient<T>(string address = null, ushort port = 0) where T : Transport
        {
            var multipass = GetMultipass();
            
            if (multipass == null) return false;
            
            if (address != null)
            {
                multipass.SetClientAddress(address);
                
                if (port != 0) multipass.SetPort(port, multipass.GetTransport<T>().Index);
            }
            
            multipass.SetClientTransport<T>();
            
            _networkManager.ClientManager.OnClientConnectionState += ClientCallback;
            
            if (multipass.StartConnection(false)) return true;
            
            _networkManager.ClientManager.OnClientConnectionState -= ClientCallback;
            
            return false;
        }
        
        public void StopHost()
        {
            _networkManager.ServerManager.StopConnection(false);
            _networkManager.ClientManager.StopConnection();
        }
        
        public void StopServer()
        {
            _networkManager.ServerManager.StopConnection(false);
        }
        
        public void StopClient()
        {
            _networkManager.ClientManager.StopConnection();
        }
        
        private Multipass GetMultipass()
        {
            return _networkManager.TransportManager.GetTransport<Multipass>() as Multipass;
        }
        
        private void ClientCallback(ClientConnectionStateArgs state)
        {
            switch (state.ConnectionState)
            {
                case LocalConnectionState.Started:
                    break;
                case LocalConnectionState.Stopped:
                    SceneManager.LoadScene(OfflineSceneName);
                    _networkManager.ClientManager.OnClientConnectionState -= ClientCallback;
                    break;
            }
        }
        
        private void ServerCallback(ServerConnectionStateArgs state)
        {
            switch (state.ConnectionState)
            {
                case LocalConnectionState.Started:
                {
                    _networkManager.SceneManager.LoadGlobalScenes(new SceneLoadData(OnlineSceneName)
                    {
                        ReplaceScenes = ReplaceOption.All
                    });
                    
                    break;
                }
                case LocalConnectionState.Stopped:
                {
                    _networkManager.ServerManager.OnServerConnectionState -= ServerCallback;
                    
                    break;
                }
            }
        }
        
        public enum ConnectionType
        {
            None,
            Client,
            Server,
            Host,
        }
    }
}