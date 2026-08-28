using UnityEngine;

namespace TimeRewindGame.Core
{
    public class TimeSlowEffect : MonoBehaviour
    {
        [SerializeField] private float slowFactor = 0.5f;
        [SerializeField] private float duration = 2f;
        [SerializeField] private KeyCode triggerKey = KeyCode.Q;

        private float timer;
        private bool active;

        private void Update()
        {
            if (Input.GetKeyDown(triggerKey))
            {
                Activate();
            }

            if (active)
            {
                timer -= Time.unscaledDeltaTime;
                if (timer <= 0f)
                {
                    Time.timeScale = 1f;
                    Time.fixedDeltaTime = 0.02f;
                    active = false;
                }
            }
        }

        public void Activate()
        {
            Time.timeScale = slowFactor;
            Time.fixedDeltaTime = 0.02f * slowFactor;
            active = true;
            timer = duration;
        }
    }
}
