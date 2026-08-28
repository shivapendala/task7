using System.Collections.Generic;
using UnityEngine;

namespace TimeRewindGame.Core
{
    public class SceneCatalog : MonoBehaviour
    {
        [SerializeField] private List<string> sceneNames = new List<string>
        {
            "Bootstrap",
            "MainMenu",
            "Settings",
            "Level1",
            "Level2",
            "Level3",
            "BossArena"
        };

        public IReadOnlyList<string> Scenes => sceneNames;
    }
}
