using FishNet.Object;
using Game.Scripts.Runtime.Gameplay.Units.Player.Factories;
using Game.Scripts.Runtime.UI.Menus.Character;
using Kato.MenuManagement;
using UnityEngine;
using Zenject;

namespace Game.Scripts.Runtime.Gameplay.Units.Player
{
    public sealed class PlayerUnitSpawner : NetworkBehaviour
    {
        [SerializeField] private Transform[] _spawnPoints = new Transform[0];

        private IPlayerUnitFactory _playerUnitFactory;
        private MenuViewer _menuViewer;

        private int _nextPoint;

        [Inject]
        public void Construct(IPlayerUnitFactory playerUnitFactory, MenuViewer menuViewer)
        {
            _playerUnitFactory = playerUnitFactory;
            _menuViewer = menuViewer;
        }

        public override void OnStartClient()
        {
            base.OnStartClient();

            Debug.LogWarning($"[NET] PlayerUnitSpawner_IsOwner={base.IsOwner}");
            
            RequestSpawnPlayerUnit();
        }

        [ServerRpc(RequireOwnership = false)]
        public void RequestSpawnPlayerUnit()
        {
            if (!LocalConnection.IsActive) return;

            var player = _playerUnitFactory.Create(_spawnPoints[_nextPoint].position);

            base.Spawn(player.gameObject, LocalConnection);

            var menu = (CharacterSelectionMenu)_menuViewer.ShowWithoutCaching(_menuViewer.GetMenu<CharacterSelectionMenu>());

            menu.SelectPlayer(player);

            _nextPoint = _nextPoint < _spawnPoints.Length 
                ? _nextPoint + 1 
                : 0;
        }
    }
}