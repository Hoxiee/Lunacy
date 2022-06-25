using Lunacy.Gameplay.Camera;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

namespace Lunacy.Gameplay.Units.Player.Factories
{
    public sealed class DefaultPlayerUnitFactory : IPlayerUnitFactory
    {
        private readonly DiContainer _diContainer;
        private readonly PlayerUnit _playerUnitPrefab;
        private readonly CameraFollowing _camera;
        private readonly InputActionAsset _inputAsset;

        public DefaultPlayerUnitFactory(DiContainer diContainer, PlayerUnit playerUnitPrefab, CameraFollowing camera, 
            InputActionAsset inputAsset)
        {
            _diContainer = diContainer;
            _playerUnitPrefab = playerUnitPrefab;
            _camera = camera;
            _inputAsset = inputAsset;
        }

        public PlayerUnit Create(Vector2 at, bool localPlayer = true)
        {
            var playerUnit = _diContainer.InstantiatePrefabForComponent<PlayerUnit>(
                _playerUnitPrefab, at, Quaternion.identity, null);

            if (!localPlayer) return playerUnit;
            
            playerUnit.SetCamera(_camera);
            playerUnit.SetPlayerInput(_inputAsset);

            return playerUnit;
        }
    }
}