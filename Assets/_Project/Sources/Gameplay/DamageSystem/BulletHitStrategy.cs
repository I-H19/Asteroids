using UnityEngine;

namespace Asteroids
{
    public class BulletHitStrategy : IHitStrategy
    {
        public int DetectHits(Transform transform, RaycastHit2D[] hits)
        {
            Vector2 direction = transform.forward;
            RaycastHit2D hit = Physics2D.Raycast(transform.position, direction);

            if (!hit)
            {
                return 0;
            }

            hits[0] = hit;
            return 1;
        }
    }
}
