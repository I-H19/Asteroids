using System;
using System.Collections.Generic;
using UnityEngine;
using VContainer;

namespace Asteroids
{
    [RequireComponent(typeof(AsteroidBase), typeof(EnemyDamageSource))]
    public class Asteroid : MonoBehaviour, IEnemy
    {
        [field: SerializeField]
        public List<AsteroidFragment> Fragments { get; private set; } = new();

        private AsteroidBase _asteroidBase;
        private EnemyDamageSource _enemyDamageSource;
        private EnemyRegistry _enemyRegistry;

        [Inject]
        public void Construct(EnemyRegistry enemyRegistry)
        {
            _enemyRegistry = enemyRegistry;
            _enemyDamageSource = GetComponent<EnemyDamageSource>();
            _enemyDamageSource.Damaged += OnDamaged;
        }

        public void Init(DirectionalMoverSettings moverSettings, float damageCount)
        {
            _asteroidBase = GetComponent<AsteroidBase>();
            _asteroidBase.Init(moverSettings, damageCount);
            _asteroidBase.Mover.EnableMoving();
            _asteroidBase.Died += OnDied;
        }

        private void OnDestroy()
        {
            _enemyDamageSource.Damaged -= OnDamaged;

            if (_asteroidBase != null)
            {
                _asteroidBase.Died -= OnDied;
            }
        }

        public event Action<IEnemy> Killed;
        public IMover Mover => _asteroidBase.Mover;

        public void FixedTick()
        {
            _asteroidBase.FixedTick();
        }

        public void Kill()
        {
            foreach (AsteroidFragment fragment in Fragments)
            {
                fragment.Activate();
            }

            Destroy(gameObject);
        }

        public void AddFragment(AsteroidFragment fragment)
        {
            Fragments.Add(fragment);
        }

        private void OnDamaged()
        {
            ClearFragments();
            _enemyRegistry.UnregisterEnemy(this);
            Destroy(gameObject);
        }

        private void ClearFragments()
        {
            foreach (AsteroidFragment fragment in Fragments)
            {
                _enemyRegistry.UnregisterEnemy(fragment);
                fragment.Kill();
            }

            Fragments.Clear();
        }

        private void OnDied()
        {
            Killed?.Invoke(this);
        }
    }
}
