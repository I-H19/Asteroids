using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using VContainer;

namespace Asteroids
{
    public class EnemyPrefabProvider : IPrefabProvider
    {
        private IAssetLoader _loader;

        public Asteroid AsteroidPrefab { get; private set; }
        public AsteroidFragment AsteroidFragmentPrefab { get; private set; }
        public Ufo UfoPrefab { get; private set; }

        [Inject]
        private void Construct(IAssetLoader loader)
        {
            _loader = loader;
        }

        public async UniTask LoadAsync(CancellationToken cancellationToken)
        {
            (GameObject asteroid, GameObject fragment, GameObject ufo) = await UniTask.WhenAll(
                _loader.LoadAssetAsync<GameObject>(AssetNames.ASTEROID, cancellationToken),
                _loader.LoadAssetAsync<GameObject>(AssetNames.ASTEROID_FRAGMENT, cancellationToken),
                _loader.LoadAssetAsync<GameObject>(AssetNames.UFO, cancellationToken));

            AsteroidPrefab = asteroid.TryGetComponent(out Asteroid asteroidPrefabComponent)
                ? asteroidPrefabComponent
                : throw new InvalidOperationException($"No {nameof(Asteroid)} on {AssetNames.ASTEROID}");
            AsteroidFragmentPrefab = fragment.TryGetComponent(out AsteroidFragment asteroidFragmentPrefabComponent)
                ? asteroidFragmentPrefabComponent
                : throw new InvalidOperationException(
                    $"No {nameof(AsteroidFragment)} on {AssetNames.ASTEROID_FRAGMENT}");
            UfoPrefab = ufo.TryGetComponent(out Ufo ufoPrefabComponent)
                ? ufoPrefabComponent
                : throw new InvalidOperationException($"No {nameof(Ufo)} on {AssetNames.UFO}");
        }
    }
}