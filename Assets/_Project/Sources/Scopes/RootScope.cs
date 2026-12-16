using VContainer;
using VContainer.Unity;

namespace Asteroids
{
    public class RootScope : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            builder.Register<LocalSaveLoadProgress>(Lifetime.Singleton).As<ISaveLoadProgress>();
            builder.Register<LocalAddressableLoader>(Lifetime.Singleton).As<IAssetLoader>();
            builder.Register<FirebaseAnalyticsSender>(Lifetime.Singleton).As<IAnalyticsSender>();
            RegisterAssetProviders(builder);
        }

        private static void RegisterAssetProviders(IContainerBuilder builder)
        {
            builder.Register<EnemyPrefabProvider>(Lifetime.Singleton).As<IPrefabProvider>().AsSelf();
            builder.Register<PlayerPrefabProvider>(Lifetime.Singleton).As<IPrefabProvider>().AsSelf();
            builder.Register<WeaponPrefabProvider>(Lifetime.Singleton).As<IPrefabProvider>().AsSelf();
            builder.Register<UIPrefabProvider>(Lifetime.Singleton).As<IPrefabProvider>().AsSelf();
        }
        
    }
}