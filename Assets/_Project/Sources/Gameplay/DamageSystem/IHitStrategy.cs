using UnityEngine;

namespace Asteroids
{
    public interface IHitStrategy
    {
        public int DetectHits(Transform transform, RaycastHit2D[] hits);
    }
}