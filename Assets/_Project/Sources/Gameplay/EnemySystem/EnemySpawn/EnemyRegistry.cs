using System;
using System.Collections.Generic;

namespace Asteroids
{
    public class EnemyRegistry : IDisposable, IRestartable
    {
        private readonly List<IEnemy> _aliveEnemies = new();

        public int AliveCount { get; private set; }

        public event Action EnemyKilled;
        public event Action<IEnemy> EnemyKilledWithInfo;

        public void Dispose()
        {
            Unsubscribe();
        }

        public void RegisterEnemy(IEnemy enemy)
        {
            enemy.Killed += OnEnemyKilled;

            _aliveEnemies.Add(enemy);
            AliveCount++;
        }

        public void UnregisterEnemy(IEnemy enemy)
        {
            enemy.Killed -= OnEnemyKilled;
            _aliveEnemies.Remove(enemy);
            AliveCount--;
        }

        public void Restart()
        {
            foreach (IEnemy enemy in _aliveEnemies)
            {
                enemy.Kill();
                enemy.Killed -= OnEnemyKilled;
            }

            _aliveEnemies.Clear();
            AliveCount = 0;
        }

        public void ForEachEnemy(Action<IEnemy> action)
        {
            foreach (IEnemy enemy in _aliveEnemies)
            {
                action(enemy);
            }
        }

        private void Unsubscribe()
        {
            foreach (IEnemy enemy in _aliveEnemies)
            {
                enemy.Killed -= OnEnemyKilled;
            }
        }

        private void OnEnemyKilled(IEnemy enemy)
        {
            UnregisterEnemy(enemy);
            enemy.Kill();

            EnemyKilled?.Invoke();
            EnemyKilledWithInfo?.Invoke(enemy);
        }
    }
}
