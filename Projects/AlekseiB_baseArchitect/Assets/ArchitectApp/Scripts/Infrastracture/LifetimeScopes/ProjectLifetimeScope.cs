using VContainer;
using VContainer.Unity;

namespace ArchitectApp.Infrastracture
{
    public class ProjectLifetimeScope : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            builder.Register<InformationService>(Lifetime.Singleton);
            builder.Register<SceneService>(Lifetime.Singleton);
        }

        protected override void Awake()
        {
            base.Awake();
            DontDestroyOnLoad(this.gameObject);
        }
    }
}