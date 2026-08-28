using UnityEngine;

namespace TimeRewindGame.Core
{
    [CreateAssetMenu(fileName = "LevelDefinition", menuName = "Time Rewind/Level Definition")]
    public class LevelDefinition : ScriptableObject
    {
        public string sceneName;
        public string displayName;
        public int difficulty;
        public int goldTarget;
        public int energyTarget;
        public string objective;
        public bool requiresKey;
        public bool hasBoss;
    }
}
