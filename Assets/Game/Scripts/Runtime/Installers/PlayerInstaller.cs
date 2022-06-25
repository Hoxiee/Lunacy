using Lunacy.Gameplay.Camera;
using Lunacy.Gameplay.Units.Player;
using Lunacy.Gameplay.Units.Player.Characters;
using Lunacy.Gameplay.Units.Player.Characters.Factories;
using Lunacy.Gameplay.Units.Player.Factories;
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
        [SerializeField] private CharactersData _characters;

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
                .Bind<CharactersData>()
                .FromScriptableObject(_characters)
                .AsSingle();
            
            Container
                .Bind<ICharacterFactory>()
                .To<PlayableCharacterFactory>()
                .AsSingle();
        }
    }
}