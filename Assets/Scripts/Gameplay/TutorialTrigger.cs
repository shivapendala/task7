using UnityEngine;

namespace TimeRewindGame.Gameplay
{
    public class TutorialTrigger : MonoBehaviour
    {
        [SerializeField] private string tutorialText = "Use A/D to move and Space to jump.";
        [SerializeField] private bool onceOnly = true;

        private bool triggered;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player"))
            {
                return;
            }

            if (onceOnly && triggered)
            {
                return;
            }

            triggered = true;
            Debug.Log(tutorialText);
        }
    }
}
