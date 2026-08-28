using UnityEngine;

namespace TimeRewindGame.Core
{
    [CreateAssetMenu(fileName = "GameConfig", menuName = "Time Rewind/Game Config")]
    public class GameConfig : ScriptableObject
    {
        [Header("Player")]
        public float moveSpeed = 8f;
        public float jumpForce = 14f;
        public float airControl = 0.9f;
        public float coyoteTime = 0.12f;
        public float jumpBufferTime = 0.12f;
        public int maxHealth = 5;

        [Header("Time Rewind")]
        public float recordInterval = 0.05f;
        public float rewindDuration = 2.5f;
        public float rewindCooldown = 1.5f;
        public float maxRewindSeconds = 8f;
        public int maxPastClones = 5;

        [Header("World")]
        public float gravityScale = 2.6f;
        public float fallGravityMultiplier = 2.2f;
        public float deathYThreshold = -15f;

        [Header("Progression")]
        public int startingCoins = 0;
        public int startingEnergy = 0;
        public int startingLives = 3;

        [Header("Audio")]
        public float masterVolume = 1f;
        public float musicVolume = 0.7f;
        public float sfxVolume = 0.9f;
    }
}
