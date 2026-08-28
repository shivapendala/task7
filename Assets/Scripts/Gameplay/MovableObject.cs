using UnityEngine;

namespace TimeRewindGame.Gameplay
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class MovableObject : MonoBehaviour
    {
        [SerializeField] private Rigidbody2D rb;
        [SerializeField] private float pushForce = 3f;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.drag = 10f;
                rb.gravityScale = 1.2f;
            }
        }

        public void Push(Vector2 direction)
        {
            if (rb != null)
            {
                rb.velocity += direction * pushForce;
            }
        }
    }
}
