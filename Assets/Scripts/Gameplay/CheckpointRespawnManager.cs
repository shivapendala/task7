using UnityEngine;
using TimeRewindGame.Player;

namespace TimeRewindGame.Gameplay
{
    public class CheckpointRespawnManager : MonoBehaviour
    {
        [SerializeField] private Transform currentCheckpoint;
        [SerializeField] private PlayerController2D player;

        public void SetCheckpoint(Transform target)
        {
            currentCheckpoint = target;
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
