using UnityEngine;
using UnityEngine.SceneManagement;

namespace TimeRewindGame.Core
{
    public class SceneBootstrap : MonoBehaviour
    {
        [SerializeField] private bool autoLoadMainMenu;

        private void Awake()
        {
            if (FindObjectsOfType<SceneBootstrap>().Length > 1)
            {
                Destroy(gameObject);
                return;
            }

            if (autoLoadMainMenu && SceneManager.GetActiveScene().name == "Bootstrap")
            {
                SceneManager.LoadScene("MainMenu");
            }
        }
    }
}
