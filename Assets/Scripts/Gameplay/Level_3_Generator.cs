using UnityEngine;

namespace TimeRewindGame.Gameplay
{
    public class Level_3_Generator : MonoBehaviour
    {
        [SerializeField] private GameObject groundPrefab;
        [SerializeField] private GameObject switchPrefab;
        [SerializeField] private GameObject doorPrefab;
        [SerializeField] private GameObject enemyPrefab;
        [SerializeField] private GameObject coinPrefab;

        private void Start()
        {
            BuildEnvironment();
        }

        private void BuildEnvironment()
        {
            for (int i = -16; i <= 16; i += 2)
            {
                if (groundPrefab != null)
                {
                    Instantiate(groundPrefab, new Vector3(i, -2.2f, 0f), Quaternion.identity, transform);
                }
            }

            if (switchPrefab != null)
            {
                Instantiate(switchPrefab, new Vector3(-4.5f, -1.2f, 0f), Quaternion.identity, transform);
            }

            if (doorPrefab != null)
            {
                Instantiate(doorPrefab, new Vector3(9f, 0.2f, 0f), Quaternion.identity, transform);
            }

            if (enemyPrefab != null)
            {
                Instantiate(enemyPrefab, new Vector3(3f, -1f, 0f), Quaternion.identity, transform);
                Instantiate(enemyPrefab, new Vector3(8f, -1f, 0f), Quaternion.identity, transform);
            }

            if (coinPrefab != null)
            {
                Instantiate(coinPrefab, new Vector3(-2f, 1.5f, 0f), Quaternion.identity, transform);
                Instantiate(coinPrefab, new Vector3(2f, 2.5f, 0f), Quaternion.identity, transform);
                Instantiate(coinPrefab, new Vector3(7f, 1.5f, 0f), Quaternion.identity, transform);
            }
        }
    }
}
