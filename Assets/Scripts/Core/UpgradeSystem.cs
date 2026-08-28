using UnityEngine;

namespace TimeRewindGame.Core
{
    public class UpgradeSystem : MonoBehaviour
    {
        public int jumpLevel;
        public int rewindLevel;
        public int speedLevel;

        public void UpgradeJump()
        {
            jumpLevel++;
        }

        public void UpgradeRewind()
        {
            rewindLevel++;
        }

        public void UpgradeSpeed()
        {
            speedLevel++;
        }
    }
}
