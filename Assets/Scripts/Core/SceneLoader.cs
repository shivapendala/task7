using UnityEngine;
using UnityEngine.SceneManagement;

namespace TimeRewindGame.Core
{
    public static class SceneLoader
    {
        public static void LoadBootstrap()
        {
            LoadByName("Bootstrap");
        }

        public static void LoadMainMenu()
        {
            LoadByName("MainMenu");
        }

        public static void LoadSettings()
        {
            LoadByName("Settings");
        }

        public static void LoadLevel(int index)
        {
            LoadByName("Level" + index);
        }

        public static void LoadByName(string sceneName)
        {
            if (string.IsNullOrWhiteSpace(sceneName))
            {
                return;
            }

            if (Application.CanStreamedLevelBeLoaded(sceneName))
            {
                SceneManager.LoadScene(sceneName);
                return;
            }

            if (sceneName.StartsWith("Level"))
            {
                var fallback = "Level1";
                if (Application.CanStreamedLevelBeLoaded(fallback))
                {
                    SceneManager.LoadScene(fallback);
                }
            }
        }
    }
}
