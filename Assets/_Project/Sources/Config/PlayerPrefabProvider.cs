using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using VContainer;

namespace Asteroids
{
    public class PlayerPrefabProvider : IPrefabProvider
    {
        private IAssetLoader _loader;

        public Player PlayerPrefab { get; private set; }

        [Inject]
        private void Construct(IAssetLoader loader)
        {
            _loader = loader;
        }

        public async UniTask LoadAsync(CancellationToken cancellationToken)
        {
            GameObject prefab = await _loader.LoadAssetAsync<GameObject>(AssetNames.PLAYER_ROOT, cancellationToken);
            PlayerPrefab = prefab.TryGetComponent(out Player playerPrefabComponent)
                ? playerPrefabComponent
                : throw new InvalidOperationException($"No {nameof(Player)} on {AssetNames.PLAYER_ROOT}");
        }
    }
}
