using FishNet.Connection;
using FishNet.Object;
using UnityEngine;

namespace Lunacy.Runtime.Gameplay.Entities.Units.Player
{
    public sealed class PlayerUnitSpawner : NetworkBehaviour
    {
        [SerializeField] private PlayerUnit _playerUnit;
        [SerializeField] private Transform[] _spawnPoints = new Transform[0];
        
        private int _nextPoint;
        
        public void RequestSpawnPlayerUnit(NetworkConnection connection)
        {
            Server_SpawnPlayerUnit(connection);
        }
        
        [Server]
        [ServerRpc(RequireOwnership = false)]
        private void Server_SpawnPlayerUnit(NetworkConnection connection)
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