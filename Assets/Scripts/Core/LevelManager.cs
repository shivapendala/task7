using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TimeRewindGame.Core
{
    public class LevelManager : MonoBehaviour
    {
        [SerializeField] private List<string> levelSceneNames = new List<string>
        {
            "Level1",
            "Level2",
            "Level3",
            "BossArena"
        };

        public int CurrentLevelIndex { get; private set; }

        public void LoadNextLevel()
        {
            CurrentLevelIndex = Mathf.Clamp(CurrentLevelIndex + 1, 0, levelSceneNames.Count - 1);
            if (CurrentLevelIndex < levelSceneNames.Count)
            {
                SceneManager.LoadScene(levelSceneNames[CurrentLevelIndex]);
            }
        }

        public void LoadLevelByIndex(int index)
        {
            CurrentLevelIndex = Mathf.Clamp(index, 0, levelSceneNames.Count - 1);
            if (CurrentLevelIndex < levelSceneNames.Count)
            {
                SceneManager.LoadScene(levelSceneNames[CurrentLevelIndex]);
            }
        }
    }
}
