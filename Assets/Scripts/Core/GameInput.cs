using UnityEngine;

namespace TimeRewindGame.Core
{
    public static class GameInput
    {
        public static float HorizontalAxis()
        {
            return Input.GetAxisRaw("Horizontal");
        }

        public static bool JumpPressed()
        {
            return Input.GetKeyDown(KeyCode.Space);
        }

        public static bool RewindPressed()
        {
            return Input.GetKeyDown(KeyCode.R);
        }

        public static bool PausePressed()
        {
            return Input.GetKeyDown(KeyCode.Escape);
        }
    }
}
