using System;
using UnityEngine;

namespace TimeRewindGame.Core
{
    [Serializable]
    public class LevelData
    {
        public string levelName;
        public string sceneName;
        public int difficulty;
        public int scoreTarget;
        public int coinGoal;
        public int energyGoal;
        public string objectiveText;
        public bool requiresKey;
        public bool hasBoss;
    }
}
