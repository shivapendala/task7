using UnityEngine;

namespace TimeRewindGame.Gameplay
{
    public class EnemySpawner : MonoBehaviour
    {
        [SerializeField] private GameObject enemyPrefab;
        [SerializeField] private int spawnCount = 3;
        [SerializeField] private float spawnDelay = 1.5f;
        [SerializeField] private Vector2 spawnArea = new Vector2(5f, 2f);

        private float timer;
        private int spawned;

        private void Update()
        {
            if (enemyPrefab == null || spawned >= spawnCount)
            {
                return;
            }

            timer += Time.deltaTime;
            if (timer >= spawnDelay)
            {
                timer = 0f;
                Vector3 spawnPos = transform.position + new Vector3(Random.Range(-spawnArea.x, spawnArea.x), Random.Range(-spawnArea.y, spawnArea.y), 0f);
                Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
                spawned++;
            }
        }
    }
}
