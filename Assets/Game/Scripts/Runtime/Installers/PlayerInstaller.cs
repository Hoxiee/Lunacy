using Lunacy.Gameplay.Units.Player;
using Lunacy.Gameplay.Units.Player.Characters;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

namespace Game.Scripts.Runtime.Installers
{
    public sealed class PlayerInstaller : MonoInstaller
    {
        [SerializeField] private PlayerUnit _playerPrefab;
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
                .Bind<PlayerUnit.Factory>()
                .AsSingle()
                .WithArguments(_playerPrefab);
        }

        private void BindCharacter()
        {
            Container
                .Bind<CharacterBehaviour.Factory>()
                .AsSingle()
                .WithArguments(_playerPrefab.GetComponent<PlayerInput>());

            Container
                .Bind<CharactersData>()
                .FromScriptableObject(_characters)
                .AsSingle();
        }
    }
}