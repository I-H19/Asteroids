using System;
using VContainer;

namespace Asteroids
{
    public class GameAnalyticsData : IDisposable
    {
        private Player _player;
        private EnemyRegistry _enemyRegistry;
        private BulletFiringController _bulletFiringController;
        private GameRestarter _gameRestarter;
        public int ShotsFired { get; private set; }
        public int LaserUses { get; private set; }
        public int AsteroidsDestroyed { get; private set; }
        public int UfosDestroyed { get; private set; }


        [Inject]
        private void Construct(
            Player player,
            BulletFiringController bulletFiringController,
            EnemyRegistry enemyRegistry,
            GameRestarter gameRestarter)
        {
            _bulletFiringController = bulletFiringController;
            _enemyRegistry = enemyRegistry;
            _player = player;
            _gameRestarter = gameRestarter;

            _player.LaserUsed += IncreaseLaserUses;
            _bulletFiringController.Fired += IncreaseShotsFired;
            _enemyRegistry.EnemyKilledWithInfo += OnEnemyKilled;
            _gameRestarter.Restarted += Reset;
        }

        public void IncreaseShotsFired()
        {
            ShotsFired++;
        }

        public void IncreaseLaserUses()
        {
            LaserUses++;
        }


        public void Reset()
        {
            ShotsFired = 0;
            LaserUses = 0;
            AsteroidsDestroyed = 0;
            UfosDestroyed = 0;
        }

        public void Dispose()
        {
            _player.LaserUsed -= IncreaseLaserUses;
            _bulletFiringController.Fired -= IncreaseShotsFired;
            _enemyRegistry.EnemyKilledWithInfo -= OnEnemyKilled;
            _gameRestarter.Restarted -= Reset;
        }

        private void OnEnemyKilled(IEnemy enemy)
        {
            if (enemy is Asteroid or AsteroidFragment)
            {
                AsteroidsDestroyed++;
            }

            if (enemy is Ufo)
            {
                UfosDestroyed++;
            }
        }
    }
}