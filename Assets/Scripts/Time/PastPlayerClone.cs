using System.Collections.Generic;
using UnityEngine;

namespace TimeRewindGame.Time
{
    public class PastPlayerClone : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private Color ghostColor = new Color(0.4f, 0.9f, 1f, 0.6f);

        private readonly Queue<TimeRecordFrame> frames = new Queue<TimeRecordFrame>();

        public void SetFrames(List<TimeRecordFrame> recordedFrames)
        {
            frames.Clear();
            foreach (var frame in recordedFrames)
            {
                frames.Enqueue(frame);
            }
        }

        private void Update()
        {
            if (frames.Count == 0)
            {
                return;
            }

            var frame = frames.Dequeue();
            transform.position = frame.position;
            transform.eulerAngles = new Vector3(0f, 0f, frame.rotation);
        }

        private void Awake()
        {
            if (spriteRenderer == null)
            {
                spriteRenderer = GetComponent<SpriteRenderer>();
            }

            if (spriteRenderer != null)
            {
                spriteRenderer.color = ghostColor;
            }
        }
    }
}
