using UnityEngine;

namespace TimeRewindGame.Gameplay
{
    public class Switch : MonoBehaviour
    {
        [SerializeField] private bool active;
        [SerializeField] private Door linkedDoor;

        public bool IsActive => active;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player") && !other.CompareTag("MovableObject"))
            {
                return;
            }

            active = true;
            if (linkedDoor != null)
            {
                linkedDoor.SetOpen(true);
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (!other.CompareTag("Player") && !other.CompareTag("MovableObject"))
            {
                return;
            }

            active = false;
            if (linkedDoor != null)
            {
                linkedDoor.SetOpen(false);
            }
        }
    }
}
