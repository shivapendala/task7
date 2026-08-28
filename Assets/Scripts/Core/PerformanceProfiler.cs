using UnityEngine;

namespace TimeRewindGame.Core
{
    public class PerformanceProfiler : MonoBehaviour
    {
        [SerializeField] private int frameSampleSize = 60;
        [SerializeField] private float updateInterval = 1f;

        private int frameCount;
        private float accumTime;

        private void Update()
        {
            frameCount++;
            accumTime += Time.unscaledDeltaTime;

            if (accumTime >= updateInterval)
            {
                float fps = frameCount / accumTime;
                Debug.Log("FPS: " + fps.ToString("F2"));
                accumTime = 0f;
                frameCount = 0;
            }
        }
    }
}
