using UnityEngine;

namespace TimeRewindGame.Gameplay
{
    public class LevelSummary : MonoBehaviour
    {
        [SerializeField] private string levelName;
        [SerializeField] private int totalCoins;
        [SerializeField] private int totalEnergy;
        [SerializeField] private float timeSpent;

        public void UpdateSummary(string name, int coins, int energy, float seconds)
        {
            levelName = name;
            totalCoins = coins;
            totalEnergy = energy;
            timeSpent = seconds;
        }
    }
}
