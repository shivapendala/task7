using UnityEngine;
using UnityEngine.SceneManagement;

namespace TimeRewindGame.Gameplay
{
    public class SceneProgressionTracker : MonoBehaviour
    {
        [SerializeField] private string[] trackedScenes = { "Level1", "Level2", "Level3", "BossArena" };

        private void Update()
        {
            string current = SceneManager.GetActiveScene().name;
            if (System.Array.IndexOf(trackedScenes, current) >= 0)
            {
                Debug.Log("Progress on scene: " + current);
            }
        }
    }
}
