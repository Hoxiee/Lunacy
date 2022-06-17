using Mirror;
using UnityEngine;
using Zenject;

namespace Lunacy.Gameplay.Units.Player.Factories
{
    public sealed class DefaultPlayerUnitFactory : IPlayerUnitFactory
    {
        private readonly DiContainer _diContainer;
        private readonly PlayerUnit _playerUnitPrefab;

        public DefaultPlayerUnitFactory(DiContainer diContainer, PlayerUnit playerUnitPrefab)
        {
            _diContainer = diContainer;
            _playerUnitPrefab = playerUnitPrefab;
        }

        public PlayerUnit Create(Vector2 at)
        {
            var playerUnit = _diContainer.InstantiatePrefabForComponent<PlayerUnit>(
                _playerUnitPrefab, at, Quaternion.identity, null);

            if (NetworkManager.singleton != null && NetworkManager.singleton.isNetworkActive)
            {
                NetworkServer.AddPlayerForConnection(playerUnit.connectionToClient, playerUnit.gameObject);
            }

            return playerUnit;
        }
    }
}