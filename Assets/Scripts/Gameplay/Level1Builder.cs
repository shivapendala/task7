using UnityEngine;

namespace TimeRewindGame.Gameplay
{
    public class Level1Builder : MonoBehaviour
    {
        [SerializeField] private GameObject playerPrefab;
        [SerializeField] private GameObject exitPrefab;
        [SerializeField] private GameObject coinPrefab;
        [SerializeField] private GameObject enemyPrefab;

        private void Start()
        {
            if (playerPrefab != null)
            {
                var player = Instantiate(playerPrefab, new Vector3(-6f, 0.5f, 0f), Quaternion.identity);
                var camera = Camera.main;
                if (camera != null)
                {
                    var follow = camera.gameObject.GetComponent<Player.CameraFollow2D>();
                    if (follow == null)
                    {
                        follow = camera.gameObject.AddComponent<Player.CameraFollow2D>();
                    }
                    follow.SetTarget(player.transform);
                }
            }

            if (exitPrefab != null)
            {
                Instantiate(exitPrefab, new Vector3(9f, 0.5f, 0f), Quaternion.identity);
            }

            if (coinPrefab != null)
            {
                for (int i = 0; i < 5; i++)
                {
                    Instantiate(coinPrefab, new Vector3(-2f + i * 2f, 1.5f + (i % 2), 0f), Quaternion.identity);
                }
            }

            if (enemyPrefab != null)
            {
                Instantiate(enemyPrefab, new Vector3(2.5f, 0.5f, 0f), Quaternion.identity);
            }
        }
    }
}
