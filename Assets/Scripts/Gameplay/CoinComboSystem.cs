using UnityEngine;

namespace TimeRewindGame.Gameplay
{
    public class CoinComboSystem : MonoBehaviour
    {
        [SerializeField] private int comboCount;
        [SerializeField] private int comboMultiplier = 2;

        public void RegisterCoinPickup()
        {
            comboCount++;
        }

        public int CurrentComboScore()
        {
            return comboCount * comboMultiplier;
        }
    }
}
