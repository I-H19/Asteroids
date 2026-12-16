using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using VContainer;

namespace Asteroids
{
    public class WeaponPrefabProvider : IPrefabProvider
    {
        private IAssetLoader _loader;

        public Bullet BulletPrefab { get; private set; }

        [Inject]
        private void Construct(IAssetLoader loader)
        {
            _loader = loader;
        }

        public async UniTask LoadAsync(CancellationToken cancellationToken)
        {
            GameObject prefab = await _loader.LoadAssetAsync<GameObject>(AssetNames.BULLET, cancellationToken );
            BulletPrefab = prefab.TryGetComponent(out Bullet bulletPrefabComponent)
                ? bulletPrefabComponent
                : throw new InvalidOperationException($"No {nameof(Bullet)} on {AssetNames.BULLET}");
        }
    }
}
