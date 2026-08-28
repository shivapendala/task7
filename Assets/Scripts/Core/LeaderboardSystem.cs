using System.Collections.Generic;
using UnityEngine;

namespace TimeRewindGame.Core
{
    public class LeaderboardSystem : MonoBehaviour
    {
        private readonly List<LeaderboardEntry> entries = new List<LeaderboardEntry>();

        public void AddScore(string playerName, int score, int levelReached)
        {
            entries.Add(new LeaderboardEntry
            {
                playerName = playerName,
                score = score,
                levelReached = levelReached
            });

            entries.Sort((a, b) => b.score.CompareTo(a.score));
        }

        public IReadOnlyList<LeaderboardEntry> Entries => entries;
    }
}
