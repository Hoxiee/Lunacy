using Lunacy.Core.Services.Settings.StateMachine;
using Lunacy.Core.Services.Settings.StateMachine.States;
using Zenject;

namespace Lunacy.Core.Services.Settings
{
    public sealed class GameRunner : IInitializable, ITickable
    {
        public BootstrapState BootstrapState { get; private set; }
        public MainMenuState MainMenuState { get; private set; }
        public LobbyState LobbyState { get; private set; }
        public GameplayState GameplayState { get; private set; }

        private readonly GameStateMachine _stateMachine = new();

        public GameRunner(SceneLoader sceneLoader)
        {
            BootstrapState = new BootstrapState(this, _stateMachine);
            MainMenuState = new MainMenuState(this, _stateMachine, sceneLoader);
            LobbyState = new LobbyState(this, _stateMachine, sceneLoader);
            GameplayState = new GameplayState(this, _stateMachine, sceneLoader);
        }

        #if !UNITY_EDITOR
        public void Initialize()
        {
            _stateMachine.Init(BootstrapState);
        }
        #endif

        #if UNITY_EDITOR
        public void Initialize()
        {
            GameState state = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name switch
            {
                "BootstrapScene" => BootstrapState,
                "MainMenuScene" => MainMenuState,
                "LobbyScene" => LobbyState,
                "GameplayScene" => GameplayState,
                _ => null
            };

            if (state == null)
            {
                UnityEngine.Debug.LogWarning($"<color=red>Game can't start from this scene!</color> Auto-redirect to BootstrapScene");
                state = BootstrapState;
            }
            
            _stateMachine.Init(state);
        }
        #endif

        public void Tick()
        {
            _stateMachine.CurrentState.Tick();
        }

        public void RequestState(GameState newState)
        {
            if (_stateMachine.CurrentState.GetType() == newState.GetType()) return;
            
            _stateMachine.ChangeState(newState);
        }
    }
}