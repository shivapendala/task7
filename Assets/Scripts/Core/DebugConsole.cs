using UnityEngine;

namespace TimeRewindGame.Core
{
    public class DebugConsole : MonoBehaviour
    {
        [SerializeField] private bool enabledInBuild = false;

        private void Update()
        {
            if (!enabledInBuild)
            {
                return;
            }

            if (Input.GetKeyDown(KeyCode.BackQuote))
            {
                Debug.Log("Debug console toggled");
            }
        }
    }
}
