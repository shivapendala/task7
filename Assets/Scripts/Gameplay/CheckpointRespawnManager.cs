using UnityEngine;
using TimeRewindGame.Player;

namespace TimeRewindGame.Gameplay
{
    public class CheckpointRespawnManager : MonoBehaviour
    {
        [SerializeField] private Transform currentCheckpoint;
        [SerializeField] private PlayerController2D player;

        public Transform CurrentCheckpoint => currentCheckpoint;

        public void SetCheckpoint(Transform target)
        {
            currentCheckpoint = target;
        }

        public Vector3 GetRespawnPosition()
        {
            return currentCheckpoint != null ? currentCheckpoint.position : Vector3.zero;
        }

        public void RespawnPlayer()
        {
            if (player == null)
            {
                player = FindObjectOfType<PlayerController2D>();
            }

            if (player != null && currentCheckpoint != null)
            {
                player.Respawn(currentCheckpoint.position);
            }
        }
    }
}
