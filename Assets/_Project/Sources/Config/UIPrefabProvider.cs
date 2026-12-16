using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using VContainer;

namespace Asteroids
{
    public class UIPrefabProvider : IPrefabProvider
    {
        private IAssetLoader _loader;

        public GameView GameViewPrefab { get; private set; }

        [Inject]
        private void Construct(IAssetLoader loader)
        {
            _loader = loader;
        }

        public async UniTask LoadAsync(CancellationToken cancellationToken)
        {
            GameObject prefab = await _loader.LoadAssetAsync<GameObject>(AssetNames.UI_ROOT, cancellationToken);
            GameViewPrefab = prefab.TryGetComponent(out GameView gameViewPrefabComponent)
                ? gameViewPrefabComponent
                : throw new InvalidOperationException($"No {nameof(GameView)} on {AssetNames.UI_ROOT}");
        }
    }
}
