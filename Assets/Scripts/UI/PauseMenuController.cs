using UnityEngine;
using UnityEngine.UI;
using TimeRewindGame.Core;

namespace TimeRewindGame.UI
{
    public class PauseMenuController : MonoBehaviour
    {
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button mainMenuButton;
        [SerializeField] private Button quitButton;

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                TogglePause();
            }
        }

        public void TogglePause()
        {
            if (GameManager.Instance == null)
            {
                return;
            }

            bool nextState = !GameManager.Instance.IsPaused;
            GameManager.Instance.SetPaused(nextState);
            if (pausePanel != null)
            {
                pausePanel.SetActive(nextState);
            }
        }

        private void Awake()
        {
            if (resumeButton != null)
            {
                resumeButton.onClick.AddListener(TogglePause);
            }

            if (mainMenuButton != null)
            {
                mainMenuButton.onClick.AddListener(() => SceneLoader.LoadMainMenu());
            }

            if (quitButton != null)
            {
                quitButton.onClick.AddListener(Application.Quit);
            }
        }
    }
}
