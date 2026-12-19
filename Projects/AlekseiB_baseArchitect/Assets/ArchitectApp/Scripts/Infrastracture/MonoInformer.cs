using UnityEngine;

namespace ArchitectApp.Infrastracture
{
    public class MonoInformer : MonoBehaviour
    {
        private InformationService _service;
        
        private void MonoConstruct()
        {
            _service = ServiceLocator.Resolve<InformationService>();
        }

        private void Start()
        {
            //need rework
            MonoConstruct();
            
            
            _service.PublishMessage("Start game");
        }
    }
}