using UnityEngine;
using VContainer;

namespace ArchitectApp.Infrastracture
{
    public class EntryPoint : MonoBehaviour
    {
        private SceneService _sceneService;

        [Inject]
        private void MonoConstruct(SceneService sceneService)
        {
            _sceneService = sceneService;
        }

        private void Start()
        {
            _sceneService.LoadAsync(SceneId.MainMenu);
        }

    }
}