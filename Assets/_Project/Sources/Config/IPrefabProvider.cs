using System.Threading;
using Cysharp.Threading.Tasks;

namespace Asteroids
{
    public interface IPrefabProvider
    {
        UniTask LoadAsync(CancellationToken cancellationToken);
    }
}
