using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Asteroids
{
    public class LocalAddressableLoader : IAssetLoader
    {
        private readonly Dictionary<string, AsyncOperationHandle> _handles = new();

        public async UniTask<T> LoadAssetAsync<T>(string assetName, CancellationToken cancellationToken)
            where T : UnityEngine.Object
        {
            AsyncOperationHandle<T> handle = Addressables.LoadAssetAsync<T>(assetName);

            try
            {
                T asset = await handle.WithCancellation(cancellationToken);
                
                
                _handles.Add(assetName, handle);
                return asset;
            }
            catch 
            {
                if (handle.IsValid())
                {
                    Addressables.Release(handle);
                }
                throw;
            }
        }

        public void UnloadAllAssets()
        {
            foreach (KeyValuePair<string, AsyncOperationHandle> asyncOperationHandle in _handles)
            {
                Addressables.Release(asyncOperationHandle.Value);
            }

            _handles.Clear();
        }

        public void Dispose()
        {
            UnloadAllAssets();
        }
    }
}