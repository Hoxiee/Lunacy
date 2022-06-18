using Lunacy.Gameplay.Camera;
using Mirror;
using UnityEngine;
using Zenject;

namespace Lunacy.Gameplay.Units.Player.Factories
{
    public sealed class DefaultPlayerUnitFactory : IPlayerUnitFactory
    {
        private readonly DiContainer _diContainer;
        private readonly PlayerUnit _playerUnitPrefab;
        private readonly CameraFollowing _camera;

        public DefaultPlayerUnitFactory(DiContainer diContainer, PlayerUnit playerUnitPrefab, CameraFollowing camera)
        {
            _diContainer = diContainer;
            _playerUnitPrefab = playerUnitPrefab;
            _camera = camera;
        }

        public PlayerUnit Create(Vector2 at)
        {
            var playerUnit = _diContainer.InstantiatePrefabForComponent<PlayerUnit>(
                _playerUnitPrefab, at, Quaternion.identity, null);

            playerUnit.SetCamera(_camera);
            
            if (NetworkClient.isConnected)
            {
                NetworkServer.AddPlayerForConnection(playerUnit.connectionToClient, playerUnit.gameObject);
            }

            return playerUnit;
        }
    }
}