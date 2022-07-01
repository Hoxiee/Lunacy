using Game.Scripts.Runtime.Gameplay.Camera;
using Game.Scripts.Runtime.Gameplay.Units.Player;
using Game.Scripts.Runtime.Gameplay.Units.Player.Characters;
using Game.Scripts.Runtime.Gameplay.Units.Player.Characters.Factories;
using Game.Scripts.Runtime.Gameplay.Units.Player.Factories;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

namespace Game.Scripts.Runtime.Installers
{
    public sealed class PlayerInstaller : MonoInstaller
    {
        [SerializeField] private PlayerUnit _playerPrefab;
        [SerializeField] private InputActionAsset _playerInputActionAsset;
        [SerializeField] private CameraFollowing _cameraFollowing;
        [Space]
        [SerializeField] private CharactersHolder _characters;

        public override void InstallBindings()
        {
            BindPlayer();
            BindCharacter();
        }

        private void BindPlayer()
        {
            Container
                .Bind<IPlayerUnitFactory>()
                .To<DefaultPlayerUnitFactory>()
                .AsSingle()
                .WithArguments(_playerPrefab, _cameraFollowing, _playerInputActionAsset);
        }

        private void BindCharacter()
        {
            Container
                .Bind<CharactersHolder>()
                .FromScriptableObject(_characters)
                .AsSingle();
            
            Container
                .Bind<ICharacterFactory>()
                .To<PlayableCharacterFactory>()
                .AsSingle();
        }
    }
}