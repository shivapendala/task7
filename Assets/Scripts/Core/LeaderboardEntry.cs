using System;

namespace TimeRewindGame.Core
{
    [Serializable]
    public class LeaderboardEntry
    {
        public string playerName;
        public int score;
        public int levelReached;
    }
}
