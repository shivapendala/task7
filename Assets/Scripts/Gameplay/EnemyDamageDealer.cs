using UnityEngine;

namespace TimeRewindGame.Gameplay
{
    public class EnemyDamageDealer : MonoBehaviour
    {
        [SerializeField] private int damageAmount = 1;

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (!collision.gameObject.CompareTag("Player"))
            {
                return;
            }

            var player = collision.gameObject.GetComponent<Player.PlayerController2D>();
            if (player != null)
            {
                player.Damage(damageAmount);
            }
        }
    }
}
