using UnityEngine;

namespace TimeRewindGame.Gameplay
{
    public class KeyItem : MonoBehaviour
    {
        [SerializeField] private string keyId = "LevelKey";
        [SerializeField] private SpriteRenderer spriteRenderer;

        private void Awake()
        {
            if (spriteRenderer == null)
            {
                spriteRenderer = GetComponent<SpriteRenderer>();
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player"))
            {
                return;
            }

            if (Inventory.Instance != null)
            {
                Inventory.Instance.AddKey(keyId);
            }

            Destroy(gameObject);
        }
    }
}
