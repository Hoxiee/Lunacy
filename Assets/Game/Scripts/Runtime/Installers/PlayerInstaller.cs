using Game.Scripts.Runtime.Gameplay.Camera;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

namespace Game.Scripts.Runtime.Installers
{
    public sealed class PlayerInstaller : MonoInstaller
    {
        [SerializeField] private InputActionAsset _playerInputActionAsset;
        [SerializeField] private CameraFollowing _cameraFollowing;

        public override void InstallBindings()
        {
            BindPlayer();
        }

        private void BindPlayer()
        {
            Container
                .Bind<InputActionAsset>()
                .FromInstance(_playerInputActionAsset)
                .AsSingle();

            Container
                .Bind<CameraFollowing>()
                .FromInstance(_cameraFollowing)
                .AsSingle();
        }
    }
}