using ArchitectApp.Core;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace ArchitectApp.Infrastracture
{
    public class ProjectLifetimeScope : LifetimeScope
    {
        [SerializeField] private PlayerProfileDataSO _defaultPlayerData;
        
        protected override void Configure(IContainerBuilder builder)
        {
            builder.Register<InformationService>(Lifetime.Singleton);
            builder.Register<SceneService>(Lifetime.Singleton);
            builder.RegisterInstance<PlayerService>(new PlayerService(_defaultPlayerData.ProfileData));
        }

        protected override void Awake()
        {
            base.Awake();
            DontDestroyOnLoad(this.gameObject);
        }
    }
}