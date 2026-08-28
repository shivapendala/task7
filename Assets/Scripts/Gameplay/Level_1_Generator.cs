using UnityEngine;

namespace TimeRewindGame.Gameplay
{
    public class Level_1_Generator : MonoBehaviour
    {
        [SerializeField] private GameObject groundPrefab;
        [SerializeField] private GameObject coinPrefab;
        [SerializeField] private GameObject keyPrefab;
        [SerializeField] private GameObject doorPrefab;
        [SerializeField] private GameObject enemyPrefab;

        private void Start()
        {
            BuildEnvironment();
        }

        private void BuildEnvironment()
        {
            for (int i = -12; i <= 12; i += 2)
            {
                if (groundPrefab != null)
                {
                    Instantiate(groundPrefab, new Vector3(i, -2f, 0f), Quaternion.identity, transform);
                }
            }

            if (coinPrefab != null)
            {
                Instantiate(coinPrefab, new Vector3(-5f, 1.5f, 0f), Quaternion.identity, transform);
                Instantiate(coinPrefab, new Vector3(0f, 2f, 0f), Quaternion.identity, transform);
                Instantiate(coinPrefab, new Vector3(5f, 1.5f, 0f), Quaternion.identity, transform);
            }

            if (keyPrefab != null)
            {
                Instantiate(keyPrefab, new Vector3(7f, 1f, 0f), Quaternion.identity, transform);
            }

            if (doorPrefab != null)
            {
                Instantiate(doorPrefab, new Vector3(10f, 0.5f, 0f), Quaternion.identity, transform);
            }

            if (enemyPrefab != null)
            {
                Instantiate(enemyPrefab, new Vector3(2f, -0.8f, 0f), Quaternion.identity, transform);
            }
        }
    }
}
