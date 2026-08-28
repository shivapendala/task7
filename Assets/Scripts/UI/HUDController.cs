using UnityEngine;
using UnityEngine.UI;
using TimeRewindGame.Gameplay;
using TimeRewindGame.Player;

namespace TimeRewindGame.UI
{
    public class HUDController : MonoBehaviour
    {
        [SerializeField] private PlayerController2D player;
        [SerializeField] private Inventory inventory;
        [SerializeField] private Text healthText;
        [SerializeField] private Text coinsText;
        [SerializeField] private Text energyText;
        [SerializeField] private Text scoreText;

        private void Update()
        {
            if (player != null)
            {
                if (healthText != null)
                {
                    healthText.text = "HP: " + player.CurrentHealth + " / " + player.MaxHealth;
                }
            }

            if (inventory != null)
            {
                if (coinsText != null)
                {
                    coinsText.text = "Coins: " + inventory.Coins;
                }

                if (energyText != null)
                {
                    energyText.text = "Energy: " + inventory.Energy;
                }
            }
        }
    }
}
