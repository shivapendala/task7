using UnityEngine;
using UnityEngine.Events;

namespace TimeRewindGame.Gameplay
{
    public class TimedChallenge : MonoBehaviour
    {
        [SerializeField] private float challengeTime = 20f;
        [SerializeField] private bool started;
        [SerializeField] private bool completed;
        [SerializeField] private UnityEvent onSuccess;

        private float timer;

        private void Update()
        {
            if (!started || completed)
            {
                return;
            }

            timer += Time.deltaTime;
            if (timer >= challengeTime)
            {
                completed = true;
                onSuccess?.Invoke();
            }
        }

        public void StartChallenge()
        {
            started = true;
            timer = 0f;
        }
    }
}
