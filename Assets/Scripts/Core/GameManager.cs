using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TimeRewindGame.Core
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public GameConfig Config { get; private set; }
        public int Score { get; private set; }
        public int Coins { get; private set; }
        public int Energy { get; private set; }
        public int LevelIndex { get; private set; }
        public bool IsPaused { get; private set; }

        private readonly List<string> achievements = new List<string>();

        public void Initialize(GameConfig config)
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            Config = config;
            DontDestroyOnLoad(gameObject);
        }

        public void LoadScene(string sceneName)
        {
            SceneManager.LoadScene(sceneName);
        }

        public void SetPaused(bool isPaused)
        {
            IsPaused = isPaused;
            Time.timeScale = isPaused ? 0f : 1f;
        }

        public void AddScore(int amount)
        {
            Score += amount;
        }

        public void AddCoins(int amount)
        {
            Coins += amount;
        }

        public void AddEnergy(int amount)
        {
            Energy += amount;
        }

        public void UnlockAchievement(string id)
        {
            if (achievements.Contains(id))
            {
                return;
            }

            achievements.Add(id);
        }

        public bool HasAchievement(string id)
        {
            return achievements.Contains(id);
        }
    }
}
