using UnityEngine;

namespace TimeRewindGame.Gameplay
{
    public class CollectibleTracker : MonoBehaviour
    {
        [SerializeField] private int totalCoinsCollected;
        [SerializeField] private int totalEnergyCollected;

        public void RegisterCoin()
        {
            totalCoinsCollected++;
        }

        public void RegisterEnergy()
        {
            totalEnergyCollected++;
        }

        public int TotalCoinsCollected => totalCoinsCollected;
        public int TotalEnergyCollected => totalEnergyCollected;
    }
}
