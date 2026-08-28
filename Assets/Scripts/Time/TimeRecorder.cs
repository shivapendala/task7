using System.Collections.Generic;
using UnityEngine;
using TimeRewindGame.Core;

namespace TimeRewindGame.Time
{
    public class TimeRecorder : MonoBehaviour
    {
        [SerializeField] private GameConfig config;
        [SerializeField] private float recordInterval = 0.05f;
        [SerializeField] private float maxRewindSeconds = 8f;

        private readonly List<TimeRecordFrame> records = new List<TimeRecordFrame>();
        private float timer;
        private bool isRewinding;

        public bool IsRewinding => isRewinding;

        private void Awake()
        {
            config = GameManager.Instance != null ? GameManager.Instance.Config : config;
            if (config != null)
            {
                recordInterval = config.recordInterval;
                maxRewindSeconds = config.maxRewindSeconds;
            }
        }

        private void Update()
        {
            if (isRewinding)
            {
                return;
            }

            timer += Time.deltaTime;
            if (timer >= recordInterval)
            {
                timer = 0f;
                CaptureCurrentState();
            }
        }

        private void CaptureCurrentState()
        {
            var frame = new TimeRecordFrame
            {
                position = transform.position,
                velocity = GetComponent<Rigidbody2D>().velocity,
                rotation = transform.eulerAngles.z,
                recordedAt = Time.time,
                health = GetComponent<Player.PlayerController2D>().CurrentHealth,
                active = true
            };

            records.Add(frame);

            int maxFrames = Mathf.CeilToInt(maxRewindSeconds / recordInterval);
            if (records.Count > maxFrames)
            {
                records.RemoveAt(0);
            }
        }

        public void Rewind()
        {
            if (records.Count == 0 || isRewinding)
            {
                return;
            }

            isRewinding = true;
            StartCoroutine(RewindRoutine());
        }

        private System.Collections.IEnumerator RewindRoutine()
        {
            while (records.Count > 0 && isRewinding)
            {
                var frame = records[records.Count - 1];
                records.RemoveAt(records.Count - 1);
                transform.position = frame.position;
                if (TryGetComponent<Rigidbody2D>(out var rb))
                {
                    rb.velocity = frame.velocity;
                }

                transform.eulerAngles = new Vector3(0f, 0f, frame.rotation);
                if (TryGetComponent<Player.PlayerController2D>(out var player))
                {
                    player.Respawn(frame.position);
                }

                yield return new WaitForSeconds(recordInterval);
            }

            isRewinding = false;
        }
    }
}
