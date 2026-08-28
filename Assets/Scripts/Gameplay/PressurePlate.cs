using UnityEngine;

namespace TimeRewindGame.Gameplay
{
    public class PressurePlate : MonoBehaviour
    {
        [SerializeField] private bool activated;
        [SerializeField] private Door linkedDoor;
        [SerializeField] private float triggerDepth = 0.25f;

        public bool Activated => activated;

        private void OnTriggerStay2D(Collider2D other)
        {
            if (!other.CompareTag("Player") && !other.CompareTag("MovableObject"))
            {
                return;
            }

            activated = true;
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

            activated = false;
            if (linkedDoor != null)
            {
                linkedDoor.SetOpen(false);
            }
        }
    }
}
