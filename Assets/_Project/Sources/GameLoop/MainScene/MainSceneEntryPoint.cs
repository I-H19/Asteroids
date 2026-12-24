using VContainer;
using VContainer.Unity;

namespace Asteroids
{
    public class MainSceneEntryPoint : IInitializable
    {
        private AsteroidFactory _asteroidFactory;
        private EnemySpawnerSettings _enemySpawnerSettings;

        private GameplayEventsBridge _gameplayEventsBridge;
        private PlayerStatsBridge _playerStatsBridge;
        private Player _player;
        private PlayerKeyboardController _playerKeyboardController;

        private SpawnOptionsTable _spawnOptionsTable;

        private UfoFactory _ufoFactory;

        private GameAnalyticsTracker _gameAnalyticsTracker;
        private GameHudPresenter _gameHudPresenter;
        private GameOverPresenter _gameOverPresenter;

        [Inject]
        public void Construct(
            PlayerKeyboardController playerKeyboardController,
            UfoFactory ufoFactory,
            Player player,
            GameplayEventsBridge gameplayEventsBridge,
            PlayerStatsBridge playerStatsBridge,
            SpawnOptionsTable spawnOptionsTable,
            AsteroidFactory asteroidFactory,
            EnemySpawnerSettings enemySpawnerSettings,
            GameAnalyticsTracker gameAnalyticsTracker,
            GameHudPresenter gameHudPresenter,
            GameOverPresenter gameOverPresenter)
        {
            _player = player;
            _playerKeyboardController = playerKeyboardController;

            _gameplayEventsBridge = gameplayEventsBridge;
            _playerStatsBridge = playerStatsBridge;

            _ufoFactory = ufoFactory;
            _spawnOptionsTable = spawnOptionsTable;
            _asteroidFactory = asteroidFactory;
            _enemySpawnerSettings = enemySpawnerSettings;

            _gameAnalyticsTracker = gameAnalyticsTracker;
            _gameHudPresenter = gameHudPresenter;
            _gameOverPresenter = gameOverPresenter;
        }

        public void Initialize()
        {
            _gameHudPresenter.Init();
            _gameOverPresenter.Init();

            InitializePlayer();

            _playerStatsBridge.Init();
            _gameplayEventsBridge.Init();

            InitializeSpawnOptions();

            _gameAnalyticsTracker.Init();
        }

        private void InitializeSpawnOptions()
        {
            _spawnOptionsTable.AddSpawnOption(new(_enemySpawnerSettings.AsteroidSpawnChance, _asteroidFactory));

            _spawnOptionsTable.AddSpawnOption(new(_enemySpawnerSettings.UfoSpawnChance, _ufoFactory));
        }


        private void InitializePlayer()
        {
            _player.Init();
            _playerKeyboardController.KeyboardSubscribe();
        }
    }
}
