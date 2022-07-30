using FishNet.Connection;
using FishNet.Object;
using UnityEngine;

namespace Game.Scripts.Runtime.Gameplay.Units.Player
{
    public sealed class PlayerUnitSpawner : NetworkBehaviour
    {
        [SerializeField] private PlayerUnit _playerUnit;
        [SerializeField] private Transform[] _spawnPoints = new Transform[0];
        
        private int _nextPoint;
        
        [Client]
        public override void OnStartClient()
        {
            base.OnStartClient();

            RpcSpawnPlayerUnit(LocalConnection);
        }
        
        [Server]
        [ServerRpc(RequireOwnership = false)]
        private void RpcSpawnPlayerUnit(NetworkConnection connection = null)
        {
            if (connection == null) return;

            var player = 
                Instantiate(_playerUnit.gameObject, _spawnPoints[_nextPoint].position, Quaternion.identity);

            base.Spawn(player.gameObject, connection);

            _nextPoint = _nextPoint < _spawnPoints.Length 
                ? _nextPoint + 1 
                : 0;
        }
    }
}