using System;
using UnityEngine;

namespace Asteroids
{
    public class PlayerDamageSource : MonoBehaviour
    {
        private const int RAYCAST_BUFFER_SIZE = 128;
        private readonly RaycastHit2D[] _hits = new RaycastHit2D[RAYCAST_BUFFER_SIZE];
        private float _damageCount;
        private int _hitsCount;


        private IHitStrategy _hitStrategy;

        public event Action TargetDamaged;

        public void Damage(IDamageable target)
        {
            target.TakeDamage(_damageCount);
            TargetDamaged?.Invoke();
        }

        public void ChangeDamage(float damage)
        {
            _damageCount = damage;
        }

        public void SetHitDetectionStrategy(IHitStrategy hitStrategy)
        {
            _hitStrategy = hitStrategy;
        }

        public void Tick()
        {
            _hitsCount = _hitStrategy.DetectHits(transform, _hits);

            for (int i = 0; i < _hitsCount; i++)
            {
                TryDamage(_hits[i]);
            }
        }


        private void TryDamage(RaycastHit2D hit)
        {
            if (!hit)
            {
                return;
            }

            if (hit.transform.TryGetComponent(out EnemyLife enemyLife))
            {
                Damage(enemyLife);
            }
        }
    }
}