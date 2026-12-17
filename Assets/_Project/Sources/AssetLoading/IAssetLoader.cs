using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Object = UnityEngine.Object;

namespace Asteroids
{
    public interface IAssetLoader : IDisposable
    {
        public UniTask<T> LoadAssetAsync<T>(string assetName, CancellationToken cancellationToken) where T : Object;
        public void UnloadAllAssets();
    }
}