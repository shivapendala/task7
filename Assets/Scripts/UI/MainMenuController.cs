using UnityEngine;
using UnityEngine.UI;
using TimeRewindGame.Core;

namespace TimeRewindGame.UI
{
    public class MainMenuController : MonoBehaviour
    {
        [SerializeField] private Button startButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button quitButton;

        private void Awake()
        {
            if (startButton != null)
            {
                startButton.onClick.AddListener(() => SceneLoader.LoadLevel(1));
            }

            if (settingsButton != null)
            {
                settingsButton.onClick.AddListener(() => SceneLoader.LoadMainMenu());
            }

            if (quitButton != null)
            {
                quitButton.onClick.AddListener(Application.Quit);
            }
        }
    }
}
