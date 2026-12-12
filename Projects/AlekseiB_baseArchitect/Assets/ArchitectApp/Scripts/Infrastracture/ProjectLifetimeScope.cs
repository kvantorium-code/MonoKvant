using UnityEngine;
using VContainer.Unity;

namespace ArchitectApp.Infrastracture
{
    public sealed class ProjectLifetimeScope : LifetimeScope
    {
        protected override void Awake()
        {
            DontDestroyOnLoad(gameObject);
            base.Awake();
        }
    }
}
