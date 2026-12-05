using UnityEngine;

namespace Asteroids
{
    public class BulletHitStrategy : IHitStrategy
    {
        public int DetectHits(Transform transform, RaycastHit2D[] hits)
        {
            RaycastHit2D hit = Physics2D.Raycast(transform.position, transform.up);

            if (!hit)
            {
                return 0;
            }

            hits[0] = hit;
            return 1;
        }
    }
}