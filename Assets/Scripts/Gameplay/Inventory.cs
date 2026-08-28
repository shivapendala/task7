using System.Collections.Generic;
using UnityEngine;

namespace TimeRewindGame.Gameplay
{
    public class Inventory : MonoBehaviour
    {
        public static Inventory Instance { get; private set; }

        private readonly HashSet<string> keys = new HashSet<string>();
        private int coins;
        private int energy;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void AddKey(string keyId)
        {
            keys.Add(keyId);
        }

        public bool HasKey(string keyId)
        {
            return keys.Contains(keyId);
        }

        public void AddCoins(int amount)
        {
            coins += amount;
        }

        public void AddEnergy(int amount)
        {
            energy += amount;
        }

        public int Coins => coins;
        public int Energy => energy;
    }
}
