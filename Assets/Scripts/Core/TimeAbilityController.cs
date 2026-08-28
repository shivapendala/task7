using UnityEngine;
using TimeRewindGame.Time;

namespace TimeRewindGame.Core
{
    public class TimeAbilityController : MonoBehaviour
    {
        [SerializeField] private TimeRecorder recorder;
        [SerializeField] private KeyCode rewindKey = KeyCode.R;
        [SerializeField] private KeyCode timePulseKey = KeyCode.T;

        private void Awake()
        {
            if (recorder == null)
            {
                recorder = FindObjectOfType<TimeRecorder>();
            }
        }

        private void Update()
        {
            if (Input.GetKeyDown(rewindKey) && recorder != null)
            {
                recorder.Rewind();
            }

            if (Input.GetKeyDown(timePulseKey))
            {
                if (recorder != null)
                {
                    recorder.Rewind();
                }
            }
        }
    }
}
