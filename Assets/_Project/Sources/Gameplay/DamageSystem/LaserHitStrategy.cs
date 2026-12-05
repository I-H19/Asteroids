using UnityEngine;

namespace Asteroids
{
    public class LaserHitStrategy : IHitStrategy
    {
        private readonly ContactFilter2D _contactFilter = ContactFilter2D.noFilter;

        public int DetectHits(Transform transform, RaycastHit2D[] hits)
        {
            return Physics2D.Raycast(transform.position, transform.up, _contactFilter, hits);
        }
    }
}