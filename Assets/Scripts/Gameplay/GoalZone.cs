using UnityEngine;
using UnityEngine.Events;

namespace TimeRewindGame.Gameplay
{
    public class GoalZone : MonoBehaviour
    {
        [SerializeField] private bool activated;
        [SerializeField] private UnityEvent onGoalReached;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player"))
            {
                return;
            }

            activated = true;
            onGoalReached?.Invoke();
        }
    }
}
