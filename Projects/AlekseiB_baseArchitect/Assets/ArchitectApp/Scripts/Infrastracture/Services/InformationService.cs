using UnityEngine;

namespace ArchitectApp.Infrastracture
{
    public class InformationService
    {
        public void PublishMessage(string message)
        {
            Debug.Log(message);
        }
    }
}