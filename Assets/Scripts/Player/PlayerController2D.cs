using System.Collections;
using UnityEngine;
using TimeRewindGame.Core;

namespace TimeRewindGame.Player
{
    [RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D), typeof(SpriteRenderer))]
    public class PlayerController2D : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Rigidbody2D rb;
        [SerializeField] private BoxCollider2D boxCollider;
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private Animator animator;

        [Header("Movement")]
        [SerializeField] private float moveSpeed = 8f;
        [SerializeField] private float jumpForce = 14f;
        [SerializeField] private float coyoteTime = 0.12f;
        [SerializeField] private float jumpBufferTime = 0.12f;
        [SerializeField] private float airControl = 0.8f;

        [Header("Ground Check")]
        [SerializeField] private Transform groundCheck;
        [SerializeField] private LayerMask groundMask;
        [SerializeField] private Vector2 groundCheckSize = new Vector2(0.8f, 0.2f);

        [Header("Health")]
        [SerializeField] private int maxHealth = 5;
        [SerializeField] private int currentHealth;

        private float horizontalInput;
        private float jumpBufferTimer;
        private float coyoteTimer;
        private bool isGrounded;
        private bool isFacingRight = true;
        private bool isAlive = true;

        public int CurrentHealth => currentHealth;
        public int MaxHealth => maxHealth;
        public bool IsGrounded => isGrounded;
        public Vector2 Velocity => rb.velocity;

        private void Reset()
        {
            rb = GetComponent<Rigidbody2D>();
            boxCollider = GetComponent<BoxCollider2D>();
            spriteRenderer = GetComponent<SpriteRenderer>();
            groundCheck = transform.Find("GroundCheck");
            groundMask = LayerMask.GetMask("Default");
        }

        private void Awake()
        {
            if (rb == null) rb = GetComponent<Rigidbody2D>();
            if (boxCollider == null) boxCollider = GetComponent<BoxCollider2D>();
            if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
            if (animator == null) animator = GetComponent<Animator>();

            if (groundCheck == null)
            {
                var go = new GameObject("GroundCheck");
                go.transform.SetParent(transform);
                go.transform.localPosition = new Vector3(0f, -0.5f, 0f);
                groundCheck = go.transform;
            }

            currentHealth = maxHealth;
            rb.gravityScale = 2.6f;
        }

        private void Update()
        {
            if (!isAlive)
            {
                return;
            }

            horizontalInput = Input.GetAxisRaw("Horizontal");
            UpdateGroundedState();

            if (Input.GetButtonDown("Jump"))
            {
                jumpBufferTimer = jumpBufferTime;
            }
            else
            {
                jumpBufferTimer -= Time.deltaTime;
            }

            if (jumpBufferTimer > 0f && coyoteTimer > 0f)
            {
                Jump();
                jumpBufferTimer = 0f;
            }

            UpdateSpriteDirection();
            UpdateAnimator();
        }

        private void FixedUpdate()
        {
            if (!isAlive)
            {
                return;
            }

            float targetSpeed = horizontalInput * moveSpeed;
            float accel = isGrounded ? 1f : airControl;
            float velocityX = Mathf.Lerp(rb.velocity.x, targetSpeed, accel * Time.fixedDeltaTime * 10f);
            rb.velocity = new Vector2(velocityX, rb.velocity.y);
        }

        private void UpdateGroundedState()
        {
            isGrounded = Physics2D.OverlapBox(groundCheck.position, groundCheckSize, 0f, groundMask);
            if (isGrounded)
            {
                coyoteTimer = coyoteTime;
            }
            else
            {
                coyoteTimer -= Time.deltaTime;
            }
        }

        private void Jump()
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            isGrounded = false;
            coyoteTimer = 0f;
        }

        private void UpdateSpriteDirection()
        {
            if (horizontalInput > 0f && !isFacingRight)
            {
                Flip(true);
            }
            else if (horizontalInput < 0f && isFacingRight)
            {
                Flip(false);
            }
        }

        private void Flip(bool facingRight)
        {
            isFacingRight = facingRight;
            spriteRenderer.flipX = !facingRight;
        }

        private void UpdateAnimator()
        {
            if (animator == null)
            {
                return;
            }

            animator.SetFloat("Speed", Mathf.Abs(rb.velocity.x));
            animator.SetBool("Grounded", isGrounded);
            animator.SetFloat("VerticalVelocity", rb.velocity.y);
        }

        public void Damage(int amount)
        {
            if (!isAlive)
            {
                return;
            }

            currentHealth = Mathf.Max(0, currentHealth - amount);
            if (currentHealth <= 0)
            {
                Die();
            }
        }

        public void Heal(int amount)
        {
            currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
        }

        public void Respawn(Vector3 position)
        {
            transform.position = position;
            rb.velocity = Vector2.zero;
            currentHealth = maxHealth;
            isAlive = true;
        }

        private void Die()
        {
            isAlive = false;
            rb.velocity = Vector2.zero;
            StartCoroutine(RespawnRoutine());
        }

        private IEnumerator RespawnRoutine()
        {
            yield return new WaitForSeconds(1f);
            if (GameManager.Instance != null)
            {
                var checkpoint = FindObjectOfType<Checkpoint>();
                if (checkpoint != null)
                {
                    Respawn(checkpoint.transform.position);
                }
            }
        }

        private void OnDrawGizmosSelected()
        {
            if (groundCheck != null)
            {
                Gizmos.color = Color.green;
                Gizmos.DrawWireCube(groundCheck.position, groundCheckSize);
            }
        }
    }
}
