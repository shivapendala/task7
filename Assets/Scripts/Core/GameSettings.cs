using UnityEngine;

namespace TimeRewindGame.Core
{
    [CreateAssetMenu(fileName = "GameSettings", menuName = "Time Rewind/Game Settings")]
    public class GameSettings : ScriptableObject
    {
        [Header("Controls")]
        public KeyCode moveLeft = KeyCode.A;
        public KeyCode moveRight = KeyCode.D;
        public KeyCode jump = KeyCode.Space;
        public KeyCode rewind = KeyCode.R;
        public KeyCode pause = KeyCode.Escape;
        public KeyCode interact = KeyCode.E;

        [Header("Audio")]
        public float masterVolume = 1f;
        public float musicVolume = 0.7f;
        public float sfxVolume = 0.9f;

        [Header("Accessibility")]
        public bool enableTutorials = true;
        public bool screenShake = true;
    }
}
