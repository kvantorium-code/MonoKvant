using UnityEngine;
using UnityEngine.UI;

namespace ArchitectApp.Infrastracture
{
    public class SceneLoadingView : MonoBehaviour
    {
        [SerializeField] private Text _messageText;
        [SerializeField] private Text _percentText;
        [SerializeField] private Image _progressFill;

        private void Awake()
        {
            SceneService.RegisterLoadingView(this);
        }

        private void OnDestroy()
        {
            SceneService.UnregisterLoadingView(this);
        }

        public void SetMessage(string message)
        {
            if (_messageText != null)
            {
                _messageText.text = message;
            }
        }

        public void SetProgress(float progress)
        {
            float clamped = Mathf.Clamp01(progress);

            if (_progressFill != null)
            {
                _progressFill.fillAmount = clamped;
            }

            if (_percentText != null)
            {
                _percentText.text = $"{Mathf.RoundToInt(clamped * 100f)}%";
            }
        }
    }
}
