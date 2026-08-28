using UnityEngine;
using TimeRewindGame.Core;

namespace TimeRewindGame.Gameplay
{
    public class PlayerProgression : MonoBehaviour
    {
        [SerializeField] private int levelUnlocked = 1;
        [SerializeField] private int totalCoins;
        [SerializeField] private int totalEnergy;

        public int LevelUnlocked => levelUnlocked;

        public void AwardLevelProgress(int level)
        {
            levelUnlocked = Mathf.Max(levelUnlocked, level);
        }

        public void SaveProgress()
        {
            var data = new SaveData
            {
                highScore = GameManager.Instance != null ? GameManager.Instance.Score : 0,
                levelUnlocked = levelUnlocked,
                totalCoins = totalCoins,
                totalEnergy = totalEnergy,
                lastSceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
            };

            SaveSystem.Save(data);
        }
    }
}
