using UnityEngine;
using UnityEngine.UI;

namespace TimeRewindGame.UI
{
    public class ToastController : MonoBehaviour
    {
        [SerializeField] private Text messageText;
        [SerializeField] private GameObject toastPanel;
        [SerializeField] private float displaySeconds = 1.75f;

        private float timer;

        private void Update()
        {
            if (timer > 0f)
            {
                timer -= Time.deltaTime;
                if (timer <= 0f && toastPanel != null)
                {
                    toastPanel.SetActive(false);
                }
            }
        }

        public void Show(string message)
        {
            if (messageText != null)
            {
                messageText.text = message;
            }

            if (toastPanel != null)
            {
                toastPanel.SetActive(true);
            }

            timer = displaySeconds;
        }
    }
}
