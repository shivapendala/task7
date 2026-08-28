using UnityEngine;

namespace TimeRewindGame.Gameplay
{
    public class Checkpoint : MonoBehaviour
    {
        [SerializeField] private bool active;
        [SerializeField] private SpriteRenderer spriteRenderer;

        public bool IsActive => active;
        public Vector3 SpawnPosition => transform.position;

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

            active = true;
            if (spriteRenderer != null)
            {
                spriteRenderer.color = Color.green;
            }

            var manager = FindObjectOfType<CheckpointRespawnManager>();
            if (manager != null)
            {
                manager.SetCheckpoint(transform);
            }
        }
    }
}
