using VContainer;
using VContainer.Unity;

namespace Asteroids
{
    public class BootstrapSceneScope : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterEntryPoint<BootstrapSceneEntryPoint>();
        }
    }
}