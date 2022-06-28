#if !FishyFacepunch

using System;
using System.Collections.Generic;
using FishNet.Managing.Logging;
using FishNet.Transporting;
using FishyFacepunch.Client;
using Steamworks;
using Steamworks.Data;

namespace FishyFacepunch.Server
{
    public class ServerSocket : CommonSocket
    {
        #region Public.

        /// <summary>
        ///     Gets the current ConnectionState of a remote client on the server.
        /// </summary>
        /// <param name="connectionId">ConnectionId to get ConnectionState for.</param>
        internal RemoteConnectionState GetConnectionState(int connectionId)
        {
            //Remote clients can only have Started or Stopped states since we cannot know in between.
            if (_steamConnections.Second.ContainsKey(connectionId))
                return RemoteConnectionState.Started;
            else
                return RemoteConnectionState.Stopped;
        }

        #endregion

        #region Private.

        /// <summary>
        ///     SteamConnections for ConnectionIds.
        /// </summary>
        private readonly BidirectionalDictionary<Connection, int> _steamConnections = new();

        /// <summary>
        ///     SteamIds for ConnectionIds.
        /// </summary>
        private readonly BidirectionalDictionary<SteamId, int> _steamIds = new();

        /// <summary>
        ///     Maximum number of remote connections.
        /// </summary>
        private int _maximumClients;

        /// <summary>
        ///     Next Id to use for a connection.
        /// </summary>
        private int _nextConnectionId;

        /// <summary>
        ///     Socket for the connection.
        /// </summary>
        private FishySocketManager _socket;

        /// <summary>
        ///     ConnectionIds which can be reused.
        /// </summary>
        private readonly Queue<int> _cachedConnectionIds = new();

        /// <summary>
        ///     Contains state of the client host. True is started, false is stopped.
        /// </summary>
        private bool _clientHostStarted = false;

        /// <summary>
        ///     Packets received from local client.
        /// </summary>
        private readonly Queue<LocalPacket> _clientHostIncoming = new();

        /// <summary>
        ///     Socket for client host. Will be null if not being used.
        /// </summary>
        private ClientHostSocket _clientHost;

        #endregion

        /// <summary>
        ///     Initializes this for use.
        /// </summary>
        /// <param name="t"></param>
        internal override void Initialize(Transport t)
        {
            Initialize(t);
        }

        /// <summary>
        ///     Resets the socket if invalid.
        /// </summary>
        internal void ResetInvalidSocket()
        {
            /* Force connection state to stopped if listener is invalid.
            * Not sure if steam may change this internally so better
            * safe than sorry and check before trying to connect
            * rather than being stuck in the incorrect state. */
            if (_socket == default)
                SetLocalConnectionState(LocalConnectionState.Stopped, true);
        }

        /// <summary>
        ///     Starts the server.
        /// </summary>
        internal bool StartConnection(string address, ushort port, int maximumClients)
        {
            SteamNetworkingSockets.OnConnectionStatusChanged += OnRemoteConnectionState;

            SetMaximumClients(maximumClients);
            _nextConnectionId = 0;
            _cachedConnectionIds.Clear();

            SetLocalConnectionState(LocalConnectionState.Starting, true);

            if (_socket != null)
            {
                _socket?.Close();
                _socket = default;
            }

#if UNITY_SERVER
            _socket = SteamNetworkingSockets.CreateNormalSocket<FishySocketManager>(NetAddress.From(address, port));
#else
            _socket = SteamNetworkingSockets.CreateRelaySocket<FishySocketManager>();
#endif
            _socket.ForwardMessage = OnMessageReceived;

            SetLocalConnectionState(LocalConnectionState.Started, true);

            return true;
        }

        /// <summary>
        ///     Stops the local socket.
        /// </summary>
        internal bool StopConnection()
        {
            if (GetLocalConnectionState() == LocalConnectionState.Stopped)
                return false;

            SetLocalConnectionState(LocalConnectionState.Stopping, true);

            if (_socket != null)
            {
                SteamNetworkingSockets.OnConnectionStatusChanged -= OnRemoteConnectionState;
                _socket?.Close();
                _socket = default;
            }

            SetLocalConnectionState(LocalConnectionState.Stopped, true);

            return true;
        }

        /// <summary>
        ///     Stops a remote client from the server, disconnecting the client.
        /// </summary>
        /// <param name="connectionId">ConnectionId of the client to disconnect.</param>
        internal bool StopConnection(int connectionId)
        {
            if (connectionId == FishyFacepunch.CLIENT_HOST_ID)
            {
                if (_clientHost != null)
                {
                    _clientHost.StopConnection();
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                if (_steamConnections.Second.TryGetValue(connectionId, out var steamConn))
                {
                    return StopConnection(connectionId, steamConn);
                }
                else
                {
                    if (Transport.NetworkManager.CanLog(LoggingType.Error))
                        UnityEngine.Debug.LogError($"Steam connection not found for connectionId {connectionId}.");
                    return false;
                }
            }
        }

        /// <summary>
        ///     Stops a remote client from the server, disconnecting the client.
        /// </summary>
        /// <param name="connectionId"></param>
        /// <param name="socket"></param>
        private bool StopConnection(int connectionId, Connection socket)
        {
            socket.Close(false, 0, "Graceful disconnect");
            _steamConnections.Remove(connectionId);
            _steamIds.Remove(connectionId);
            if (Transport.NetworkManager.CanLog(LoggingType.Common))
                UnityEngine.Debug.Log($"Client with ConnectionID {connectionId} disconnected.");
            Transport.HandleRemoteConnectionState(new RemoteConnectionStateArgs(RemoteConnectionState.Stopped,
                connectionId, Transport.Index));
            _cachedConnectionIds.Enqueue(connectionId);

            return true;
        }

        /// <summary>
        ///     Called when a remote connection state changes.
        /// </summary>
        private void OnRemoteConnectionState(Connection conn, ConnectionInfo info)
        {
            ulong clientSteamID = info.Identity.SteamId;
            if (info.State == ConnectionState.Connecting)
            {
                if (_steamConnections.Count >= _maximumClients)
                {
                    if (Transport.NetworkManager.CanLog(LoggingType.Common))
                        UnityEngine.Debug.Log(
                            $"Incoming connection {clientSteamID} was rejected because would exceed the maximum connection count.");

                    conn.Close(false, 0, "Max Connection Count");
                    return;
                }

                Result res;

                if ((res = conn.Accept()) == Result.OK)
                {
                    if (Transport.NetworkManager.CanLog(LoggingType.Common))
                        UnityEngine.Debug.Log($"Accepting connection {clientSteamID}");
                }
                else
                {
                    if (Transport.NetworkManager.CanLog(LoggingType.Common))
                        UnityEngine.Debug.Log($"Connection {clientSteamID} could not be accepted: {res.ToString()}");
                }
            }
            else if (info.State == ConnectionState.Connected)
            {
                var connectionId = _cachedConnectionIds.Count > 0
                    ? _cachedConnectionIds.Dequeue()
                    : _nextConnectionId++;
                _steamConnections.Add(conn, connectionId);
                _steamIds.Add(clientSteamID, connectionId);

                if (Transport.NetworkManager.CanLog(LoggingType.Common))
                    UnityEngine.Debug.Log($"Client with SteamID {clientSteamID} connected. Assigning connection id {connectionId}");
                Transport.HandleRemoteConnectionState(new RemoteConnectionStateArgs(RemoteConnectionState.Started,
                    connectionId, Transport.Index));
            }
            else if (info.State == ConnectionState.ClosedByPeer || info.State == ConnectionState.ProblemDetectedLocally)
            {
                if (_steamConnections.TryGetValue(conn, out var connId))
                {
                    StopConnection(connId, conn);
                }
            }
            else
            {
                if (Transport.NetworkManager.CanLog(LoggingType.Common))
                    UnityEngine.Debug.Log($"Connection {clientSteamID} state changed: {info.State.ToString()}");
            }
        }


        /// <summary>
        ///     Allows for Outgoing queue to be iterated.
        /// </summary>
        internal void IterateOutgoing()
        {
            if (GetLocalConnectionState() != LocalConnectionState.Started)
                return;

            foreach (var conn in _steamConnections.FirstTypes)
            {
                conn.Flush();
            }
        }

        /// <summary>
        ///     Iterates the Incoming queue.
        /// </summary>
        internal void IterateIncoming()
        {
            //Stopped or trying to stop.
            if (GetLocalConnectionState() == LocalConnectionState.Stopped ||
                GetLocalConnectionState() == LocalConnectionState.Stopping)
                return;

            //Iterate local client packets first.
            while (_clientHostIncoming.Count > 0)
            {
                var packet = _clientHostIncoming.Dequeue();
                var segment = new ArraySegment<byte>(packet.Data, 0, packet.Length);
                Transport.HandleServerReceivedDataArgs(new ServerReceivedDataArgs(segment, (Channel) packet.Channel,
                    FishyFacepunch.CLIENT_HOST_ID, Transport.Index));
                packet.Dispose();
            }

            _socket.Receive(MAX_MESSAGES);
        }

        private void OnMessageReceived(Connection conn, IntPtr dataPtr, int size)
        {
            var (data, ch) = ProcessMessage(dataPtr, size);
            Transport.HandleServerReceivedDataArgs(new ServerReceivedDataArgs(new ArraySegment<byte>(data),
                (Channel) ch, _steamConnections[conn], Transport.Index));
        }

        /// <summary>
        ///     Sends data to a client.
        /// </summary>
        /// <param name="channelId"></param>
        /// <param name="segment"></param>
        /// <param name="connectionId"></param>
        internal void SendToClient(byte channelId, ArraySegment<byte> segment, int connectionId)
        {
            if (GetLocalConnectionState() != LocalConnectionState.Started)
                return;

            //Check if sending local client first, send and exit if so.
            if (connectionId == FishyFacepunch.CLIENT_HOST_ID)
            {
                if (_clientHost != null)
                {
                    var packet = new LocalPacket(segment, channelId);
                    _clientHost.ReceivedFromLocalServer(packet);
                }

                return;
            }

            if (_steamConnections.TryGetValue(connectionId, out var steamConn))
            {
                var res = Send(steamConn, segment, channelId);

                if (res == Result.NoConnection || res == Result.InvalidParam)
                {
                    if (Transport.NetworkManager.CanLog(LoggingType.Common))
                        UnityEngine.Debug.Log($"Connection to {connectionId} was lost.");
                    StopConnection(connectionId, steamConn);
                }
                else if (res != Result.OK)
                {
                    if (Transport.NetworkManager.CanLog(LoggingType.Error))
                        UnityEngine.Debug.LogError($"Could not send: {res.ToString()}");
                }
            }
            else
            {
                if (Transport.NetworkManager.CanLog(LoggingType.Error))
                    UnityEngine.Debug.LogError($"ConnectionId {connectionId} does not exist, data will not be sent.");
            }
        }

        /// <summary>
        ///     Gets the address of a remote connection Id.
        /// </summary>
        /// <param name="connectionId"></param>
        /// <returns></returns>
        internal string GetConnectionAddress(int connectionId)
        {
            if (_steamIds.TryGetValue(connectionId, out var steamId))
            {
                return steamId.ToString();
            }
            else
            {
                if (Transport.NetworkManager.CanLog(LoggingType.Error))
                    UnityEngine.Debug.LogError($"ConnectionId {connectionId} is invalid; address cannot be returned.");

                return string.Empty;
            }
        }


        /// <summary>
        ///     Sets maximum number of clients allowed to connect to the server. If applied at runtime and clients exceed this
        ///     value existing clients will stay connected but new clients may not connect.
        /// </summary>
        /// <param name="value"></param>
        internal void SetMaximumClients(int value)
        {
            _maximumClients = Math.Min(value, FishyFacepunch.CLIENT_HOST_ID - 1);
        }

        internal int GetMaximumClients()
        {
            return _maximumClients;
        }

        #region ClientHost (local client).

        /// <summary>
        ///     Sets ClientHost value.
        /// </summary>
        /// <param name="socket"></param>
        internal void SetClientHostSocket(ClientHostSocket socket)
        {
            _clientHost = socket;
        }

        /// <summary>
        ///     Called when the local client stops.
        /// </summary>
        internal void OnClientHostState(bool started)
        {
            _clientHostStarted = started;
            var ff = (FishyFacepunch) Transport;
            var steamId = new SteamId()
            {
                Value = ff.LocalUserSteamID
            };

            //If not started flush incoming from local client.
            if (!started)
            {
                ClearQueue(_clientHostIncoming);
                Transport.HandleRemoteConnectionState(new RemoteConnectionStateArgs(RemoteConnectionState.Stopped,
                    FishyFacepunch.CLIENT_HOST_ID, Transport.Index));
                _steamIds.Remove(steamId);
            }
            else
            {
                _steamIds[steamId] = FishyFacepunch.CLIENT_HOST_ID;
                Transport.HandleRemoteConnectionState(new RemoteConnectionStateArgs(RemoteConnectionState.Started,
                    FishyFacepunch.CLIENT_HOST_ID, Transport.Index));
            }
        }

        /// <summary>
        ///     Queues a received packet from the local client.
        /// </summary>
        internal void ReceivedFromClientHost(LocalPacket packet)
        {
            if (!_clientHostStarted)
            {
                packet.Dispose();
                return;
            }

            _clientHostIncoming.Enqueue(packet);
        }

        #endregion
    }
}
#endif // !DISABLESTEAMWORKS