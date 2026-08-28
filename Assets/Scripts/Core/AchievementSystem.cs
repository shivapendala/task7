using System.Collections.Generic;
using UnityEngine;

namespace TimeRewindGame.Core
{
    public class AchievementSystem : MonoBehaviour
    {
        private readonly HashSet<string> unlocked = new HashSet<string>();

        public bool IsUnlocked(string achievementId)
        {
            return unlocked.Contains(achievementId);
        }

        public void Unlock(string achievementId)
        {
            unlocked.Add(achievementId);
        }
    }
}
