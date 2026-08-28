using UnityEngine;
using UnityEngine.SceneManagement;

namespace TimeRewindGame.Core
{
    public static class SceneLoader
    {
        public static void LoadMainMenu()
        {
            SceneManager.LoadScene("MainMenu");
        }

        public static void LoadLevel(int index)
        {
            var sceneName = "Level" + index;
            if (Application.CanStreamedLevelBeLoaded(sceneName))
            {
                SceneManager.LoadScene(sceneName);
            }
        }
    }
}
