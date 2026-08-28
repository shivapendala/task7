using UnityEngine;

namespace TimeRewindGame.Core
{
    public class RuntimeDebugTool : MonoBehaviour
    {
        [SerializeField] private bool showDebugInfo;

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.F1))
            {
                showDebugInfo = !showDebugInfo;
            }
        }

        private void OnGUI()
        {
            if (!showDebugInfo)
            {
                return;
            }

            GUI.Label(new Rect(10, 10, 260, 30), "Debug Mode Enabled");
            GUI.Label(new Rect(10, 40, 260, 30), "Scene: " + UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
        }
    }
}
