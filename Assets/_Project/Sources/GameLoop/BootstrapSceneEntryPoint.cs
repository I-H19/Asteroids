using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;
using VContainer;
using VContainer.Unity;

namespace Asteroids
{
    public class BootstrapSceneEntryPoint : IAsyncStartable
    {
        
        private IEnumerable<IPrefabProvider> _prefabProviders;
        
        [Inject]
        private void Construct(IEnumerable<IPrefabProvider> prefabProviders)
        {
            _prefabProviders = prefabProviders;
        }
        
        public async UniTask StartAsync(CancellationToken cancellationToken)
        {
            await UniTask.WhenAll(_prefabProviders.Select(item => item.LoadAsync(cancellationToken)));

            await SceneManager.LoadSceneAsync(SceneNames.MAIN_SCENE);
        }
    }
}
