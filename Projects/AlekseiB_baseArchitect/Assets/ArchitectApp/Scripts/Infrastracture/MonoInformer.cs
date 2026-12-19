using UnityEngine;
using VContainer;

namespace ArchitectApp.Infrastracture
{
    public class MonoInformer : MonoBehaviour
    {
        private InformationService _service;
        
        [Inject]
        private void MonoConstruct(InformationService service)
        {
            _service = service;
        }

        private void Start()
        {
            _service.PublishMessage("Start game");
        }
    }
}