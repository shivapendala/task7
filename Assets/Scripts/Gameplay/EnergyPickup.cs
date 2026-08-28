using UnityEngine;

namespace TimeRewindGame.Gameplay
{
    public class EnergyPickup : MonoBehaviour
    {
        [SerializeField] private int value = 1;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player"))
            {
                return;
            }

            if (Inventory.Instance != null)
            {
                Inventory.Instance.AddEnergy(value);
            }

            Destroy(gameObject);
        }
    }
}
