using System;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace Asteroids
{
    public interface IAssetLoader : IDisposable
    {
        public UniTask<T> LoadAssetAsync<T>(string assetName, CancellationToken cancellationToken) where T : UnityEngine.Object;
        public void UnloadAllAssets();
    }
}