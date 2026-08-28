using UnityEngine;

namespace TimeRewindGame.UI
{
    public class MenuManager : MonoBehaviour
    {
        [SerializeField] private GameObject mainMenuPanel;
        [SerializeField] private GameObject settingsPanel;
        [SerializeField] private GameObject pausePanel;

        public void ShowMainMenu()
        {
            SetActive(mainMenuPanel, true);
            SetActive(settingsPanel, false);
            SetActive(pausePanel, false);
        }

        public void ShowSettings()
        {
            SetActive(mainMenuPanel, false);
            SetActive(settingsPanel, true);
            SetActive(pausePanel, false);
        }

        public void ShowPause()
        {
            SetActive(mainMenuPanel, false);
            SetActive(settingsPanel, false);
            SetActive(pausePanel, true);
        }

        private void SetActive(GameObject target, bool value)
        {
            if (target != null)
            {
                target.SetActive(value);
            }
        }
    }
}
