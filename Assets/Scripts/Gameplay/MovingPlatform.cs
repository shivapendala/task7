using UnityEngine;

namespace TimeRewindGame.Gameplay
{
    public class MovingPlatform : MonoBehaviour
    {
        [SerializeField] private Vector3 moveAxis = new Vector3(1f, 0f, 0f);
        [SerializeField] private float amplitude = 3f;
        [SerializeField] private float speed = 1f;

        private Vector3 startPosition;

        private void Awake()
        {
            startPosition = transform.position;
        }

        private void Update()
        {
            float offset = Mathf.Sin(Time.time * speed) * amplitude;
            Vector3 delta = moveAxis.normalized * offset;
            transform.position = startPosition + delta;
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.transform != null && collision.transform.parent != transform)
            {
                collision.transform.SetParent(transform);
            }
        }

        private void OnCollisionExit2D(Collision2D collision)
        {
            if (collision.transform != null && collision.transform.parent == transform)
            {
                collision.transform.SetParent(null);
            }
        }
    }
}
