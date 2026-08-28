using UnityEngine;

namespace TimeRewindGame.Gameplay
{
    public class EnemyPatrol : EnemyBase
    {
        [SerializeField] private float minX = -3f;
        [SerializeField] private float maxX = 3f;

        protected override void Awake()
        {
            base.Awake();
            startPosition = transform.position;
        }

        protected override void Update()
        {
            float moveDirection = movingRight ? 1f : -1f;
            Vector3 position = transform.position;
            position.x += moveDirection * moveSpeed * Time.deltaTime;

            if (position.x < startPosition.x + minX)
            {
                position.x = startPosition.x + minX;
                movingRight = true;
            }
            else if (position.x > startPosition.x + maxX)
            {
                position.x = startPosition.x + maxX;
                movingRight = false;
            }

            transform.position = position;
        }
    }
}
