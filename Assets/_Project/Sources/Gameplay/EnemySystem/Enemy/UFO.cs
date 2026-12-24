using System;
using UnityEngine;
using VContainer;
using Random = UnityEngine.Random;

namespace Asteroids
{
    [RequireComponent(typeof(DirectionalMover))]
    [RequireComponent(typeof(LookAtRotator))]
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(EnemyLife))]
    [RequireComponent(typeof(ScreenTeleporter))]
    [RequireComponent(typeof(EnemyDamageSource))]
    public class Ufo : MonoBehaviour, IEnemy
    {
        private DirectionalMover _directionalMover;
        private EnemyCombatSettings _enemyCombatSettings;
        private EnemyLife _enemyLife;
        private EnemyDamageSource _enemyDamageSource;
        private EnemyRegistry _enemyRegistry;
        private LookAtRotator _lookAtRotator;
        private DirectionalMoverSettings _moverSettings;
        private Player _player;
        private Rigidbody2D _rigidbody2D;
        private ScreenBoundsTracker _screenBoundsTracker;

        [Inject]
        public void Construct(
            EnemyCombatSettings enemyCombatSettings,
            ScreenBoundsTracker screenBoundsTracker,
            Player player,
            EnemyRegistry enemyRegistry)
        {
            _screenBoundsTracker = screenBoundsTracker;
            _enemyCombatSettings = enemyCombatSettings;
            _player = player;
            _enemyRegistry = enemyRegistry;
            _enemyDamageSource = GetComponent<EnemyDamageSource>();
            _enemyDamageSource.Damaged += OnDamaged;
        }

        public void Init(DirectionalMoverSettings moverSettings, float damageCount)
        {
            _moverSettings = moverSettings;

            float randomAngleDegrees = Random.Range(0f, 360f);
            gameObject.transform.rotation = Quaternion.Euler(0f, 0f, randomAngleDegrees);

            _enemyLife = GetComponent<EnemyLife>();
            _enemyLife.Init(_enemyCombatSettings.DefaultMaxHealth);

            _rigidbody2D = GetComponent<Rigidbody2D>();
            _directionalMover = GetComponent<DirectionalMover>();
            _directionalMover.Init(_moverSettings, _rigidbody2D);
            _directionalMover.EnableMoving();

            _enemyDamageSource.Init(damageCount);

            _lookAtRotator = GetComponent<LookAtRotator>();
            _lookAtRotator.Init(_player.transform);

            _screenBoundsTracker.Init(_rigidbody2D);

            _enemyLife.Died += OnDied;
        }

        private void OnDestroy()
        {
            _enemyDamageSource.Damaged -= OnDamaged;

            if (_enemyLife != null)
            {
                _enemyLife.Died -= OnDied;
            }
        }

        public IMover Mover => _directionalMover;
        public event Action<IEnemy> Killed;

        public void Kill()
        {
            Destroy(gameObject);
        }

        public void FixedTick()
        {
            _lookAtRotator.Rotate();
            _directionalMover.Move();
        }

        private void OnDamaged()
        {
            _enemyRegistry.UnregisterEnemy(this);
            Kill();
        }

        private void OnDied()
        {
            Killed?.Invoke(this);
        }
    }
}
