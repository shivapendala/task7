using UnityEngine;

namespace TimeRewindGame.Gameplay
{
    public class EnemyBase : MonoBehaviour
    {
        [SerializeField] protected float moveSpeed = 2f;
        [SerializeField] protected float patrolDistance = 3f;
        [SerializeField] protected int damage = 1;
        [SerializeField] protected Vector2 startPosition;
        [SerializeField] protected bool movingRight = true;

        protected virtual void Awake()
        {
            startPosition = transform.position;
        }

        protected virtual void Update()
        {
            float offset = Mathf.PingPong(Time.time * moveSpeed, patrolDistance) - (patrolDistance * 0.5f);
            transform.position = startPosition + new Vector2(offset, 0f);
        }

        private void OnCollisionStay2D(Collision2D collision)
        {
            if (!collision.gameObject.CompareTag("Player"))
            {
                return;
            }

            var player = collision.gameObject.GetComponent<Player.PlayerController2D>();
            if (player != null)
            {
                player.Damage(damage);
            }
        }
    }
}
