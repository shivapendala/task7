using UnityEngine;
using UnityEngine.SceneManagement;
using TimeRewindGame.Core;

namespace TimeRewindGame.Gameplay
{
    public class LevelFlowController : MonoBehaviour
    {
        [SerializeField] private string[] levelSequence = { "Level1", "Level2", "Level3", "BossArena" };
        [SerializeField] private int currentLevelIndex;
        [SerializeField] private bool autoAdvance = true;

        private void Start()
        {
            if (string.IsNullOrEmpty(SceneManager.GetActiveScene().name) || SceneManager.GetActiveScene().name == "Bootstrap")
            {
                SceneManager.LoadScene(levelSequence[0]);
            }
        }

        public void AdvanceLevel()
        {
            if (!autoAdvance)
            {
                return;
            }

            currentLevelIndex = Mathf.Clamp(currentLevelIndex + 1, 0, levelSequence.Length - 1);
            if (currentLevelIndex < levelSequence.Length)
            {
                SceneManager.LoadScene(levelSequence[currentLevelIndex]);
            }
        }

        public void RestartLevel()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        public void LoadLevelByName(string sceneName)
        {
            if (string.IsNullOrEmpty(sceneName))
            {
                return;
            }

            SceneManager.LoadScene(sceneName);
        }
    }
}
