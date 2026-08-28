using UnityEngine;
using TimeRewindGame.Core;

namespace TimeRewindGame.Gameplay
{
    public enum PowerUpType
    {
        Speed,
        Shield,
        RewindBoost,
        DoubleJump
    }

    public class PowerUp : MonoBehaviour
    {
        [SerializeField] private PowerUpType type = PowerUpType.Speed;
        [SerializeField] private int amount = 1;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player"))
            {
                return;
            }

            if (GameManager.Instance != null)
            {
                GameManager.Instance.UnlockAchievement("powerup_" + type);
            }

            Destroy(gameObject);
        }
    }
}
