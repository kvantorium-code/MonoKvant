using UnityEngine;

namespace ArchitectApp.Infrastracture
{
    public class EntryPoint : MonoBehaviour
    {
        //links
        private SceneService _sceneService;
        
        private void Awake()
        {
            DontDestroyOnLoad(this.gameObject);
        }

        private void Start()
        {
            Initialize();
            StartGame();
        }

        private void Initialize()
        {
            _sceneService = new SceneService();
            ServiceLocator.Register<SceneService>(_sceneService);
            ServiceLocator.Register<InformationService>(new InformationService());
        }
        
        private void StartGame()
        {
            _sceneService.LoadAsync(SceneId.MainMenu);
        }

    }
}