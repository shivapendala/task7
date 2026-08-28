using UnityEngine;

namespace TimeRewindGame.Gameplay
{
    public class Door : MonoBehaviour
    {
        [SerializeField] private bool open;
        [SerializeField] private bool requiresKey;
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private Collider2D doorCollider;

        public bool IsOpen => open;

        private void Awake()
        {
            if (spriteRenderer == null)
            {
                spriteRenderer = GetComponent<SpriteRenderer>();
            }

            if (doorCollider == null)
            {
                doorCollider = GetComponent<Collider2D>();
            }

            UpdateVisualState();
        }

        public void SetOpen(bool value)
        {
            open = value;
            if (doorCollider != null)
            {
                doorCollider.enabled = !open;
            }

            UpdateVisualState();
        }

        private void UpdateVisualState()
        {
            if (spriteRenderer != null)
            {
                spriteRenderer.color = open ? Color.green : Color.gray;
            }
        }

        public void TryUnlock(bool hasKey)
        {
            if (!requiresKey || hasKey)
            {
                SetOpen(true);
            }
        }
    }
}
