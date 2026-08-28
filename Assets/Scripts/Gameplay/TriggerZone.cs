using UnityEngine;
using UnityEngine.Events;

namespace TimeRewindGame.Gameplay
{
    public class TriggerZone : MonoBehaviour
    {
        [SerializeField] private bool oneShot = true;
        [SerializeField] private UnityEvent onEnter;
        [SerializeField] private UnityEvent onExit;

        private bool triggered;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (oneShot && triggered)
            {
                return;
            }

            if (!other.CompareTag("Player"))
            {
                return;
            }

            triggered = true;
            onEnter?.Invoke();
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (!other.CompareTag("Player"))
            {
                return;
            }

            onExit?.Invoke();
        }
    }
}
