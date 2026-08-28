using UnityEngine;

namespace TimeRewindGame.Gameplay
{
    public class Hazard : MonoBehaviour
    {
        [SerializeField] private int damage = 1;
        [SerializeField] private bool lethal; 

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player"))
            {
                return;
            }

            var player = other.GetComponent<Player.PlayerController2D>();
            if (player == null)
            {
                return;
            }

            player.Damage(lethal ? player.MaxHealth : damage);
        }
    }
}
