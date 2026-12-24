using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Asteroids
{
    public class MainSceneScope : LifetimeScope
    {
        [Header("Core")] [SerializeField] private Camera _camera;

        [Header("Player")] [SerializeField] private PlayerMovementSettings _playerMovementSettings;

        [SerializeField] private PlayerCombatSettings _playerCombatSettings;

        [SerializeField] private EnemySpawnerSettings _enemySpawnerSettings;
        [SerializeField] private EnemyMovingSettings _enemyMovingSettings;
        [SerializeField] private EnemyCombatSettings _enemyCombatSettings;

        protected override void Configure(IContainerBuilder builder)
        {
            UIPrefabProvider uiPrefabProvider = Parent.Container.Resolve<UIPrefabProvider>();
            PlayerPrefabProvider playerPrefabProvider = Parent.Container.Resolve<PlayerPrefabProvider>();

            RegisterAnalytics(builder);
            RegisterEntryPoints(builder);
            RegisterCore(builder);
            RegisterPlayer(builder, playerPrefabProvider);
            RegisterGameplay(builder);
            RegisterGameFlow(builder);
            RegisterFactories(builder);
            RegisterUI(builder, uiPrefabProvider);
        }

        private static void RegisterAnalytics(IContainerBuilder builder)
        {
            builder.Register<GameAnalyticsData>(Lifetime.Singleton);
            builder.Register<GameAnalyticsTracker>(Lifetime.Singleton);
        }

        private void RegisterUI(IContainerBuilder builder, UIPrefabProvider prefabProvider)
        {
            builder.RegisterComponentInNewPrefab(prefabProvider.GameViewPrefab, Lifetime.Singleton);

            builder.Register<GameHudPresenter>(Lifetime.Singleton).AsSelf().AsImplementedInterfaces();
            builder.Register<GameOverPresenter>(Lifetime.Singleton).AsSelf().AsImplementedInterfaces();
            builder.Register<GameModel>(Lifetime.Singleton);
            builder.Register<GameplayEventsBridge>(Lifetime.Singleton);
            builder.Register<PlayerStatsBridge>(Lifetime.Singleton);
            builder.Register<PlayerStats>(Lifetime.Singleton);
        }

        private static void RegisterEntryPoints(IContainerBuilder builder)
        {
            builder.RegisterEntryPoint<MainSceneEntryPoint>();
        }

        private void RegisterCore(IContainerBuilder builder)
        {
            builder.RegisterComponent(_camera);

            builder.Register<SceneTickDriver>(Lifetime.Singleton).AsSelf().AsImplementedInterfaces();

            builder.Register<KeyboardMonitor>(Lifetime.Singleton).AsSelf().AsImplementedInterfaces();
        }

        private void RegisterPlayer(IContainerBuilder builder, PlayerPrefabProvider prefabProvider)
        {
            builder.RegisterComponentInNewPrefab(prefabProvider.PlayerPrefab, Lifetime.Singleton)
                .AsSelf()
                .AsImplementedInterfaces();


            builder.RegisterComponent(_playerMovementSettings);
            builder.RegisterComponent(_playerCombatSettings);

            builder.RegisterInstance(_playerMovementSettings.MoverSettings);
            builder.RegisterInstance(_playerMovementSettings.RotationSettings);

            builder.Register<BulletRegistry>(Lifetime.Singleton).AsSelf().AsImplementedInterfaces();
            builder.Register<BulletFactory>(Lifetime.Singleton).AsSelf();
            builder.Register<BulletSystem>(Lifetime.Singleton).AsSelf().AsImplementedInterfaces();
            builder.Register<BulletFiringController>(Lifetime.Singleton).AsSelf().AsImplementedInterfaces();

            builder.Register<PlayerKeyboardController>(Lifetime.Singleton).AsSelf().AsImplementedInterfaces();
        }

        private void RegisterGameplay(IContainerBuilder builder)
        {
            builder.RegisterComponent(_enemySpawnerSettings);
            builder.RegisterComponent(_enemyMovingSettings);
            builder.RegisterComponent(_enemyCombatSettings);

            builder.Register<ScreenBoundsTracker>(Lifetime.Transient);
            builder.Register<AsteroidSplitter>(Lifetime.Singleton);
            builder.Register<EnemySpawner>(Lifetime.Singleton).AsSelf().AsImplementedInterfaces();
            builder.Register<EnemyDriver>(Lifetime.Singleton).AsSelf().AsImplementedInterfaces();
            builder.Register<EnemyRegistry>(Lifetime.Singleton).AsSelf().AsImplementedInterfaces();
            builder.Register<SpawnOptionsTable>(Lifetime.Singleton);
            builder.Register<BulletHitStrategy>(Lifetime.Singleton);
            builder.Register<LaserHitStrategy>(Lifetime.Singleton);
        }


        private static void RegisterGameFlow(IContainerBuilder builder)
        {
            builder.Register<GameRestarter>(Lifetime.Singleton);
            builder.Register<GameResumer>(Lifetime.Singleton);
            builder.Register<GamePause>(Lifetime.Singleton);

            builder.Register<GameFinisher>(Lifetime.Singleton).AsSelf();
        }

        private static void RegisterFactories(IContainerBuilder builder)
        {
            builder.Register<AsteroidFactory>(Lifetime.Singleton).AsSelf().AsImplementedInterfaces();
            builder.Register<UfoFactory>(Lifetime.Singleton).AsSelf().AsImplementedInterfaces();
        }
    }
}
