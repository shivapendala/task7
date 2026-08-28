using System.Collections.Generic;
using UnityEngine;

namespace TimeRewindGame.Core
{
    public class LevelRegistry : MonoBehaviour
    {
        [SerializeField] private List<LevelDefinition> levels = new List<LevelDefinition>();

        public IReadOnlyList<LevelDefinition> Levels => levels;

        public LevelDefinition GetLevel(string sceneName)
        {
            return levels.Find(level => level.sceneName == sceneName);
        }
    }
}
