using UnityEngine;

namespace TimeRewindGame.Gameplay
{
    public class Level_2_Generator : MonoBehaviour
    {
        [SerializeField] private GameObject groundPrefab;
        [SerializeField] private GameObject movingPlatformPrefab;
        [SerializeField] private GameObject coinPrefab;
        [SerializeField] private GameObject hazardPrefab;

        private void Start()
        {
            BuildEnvironment();
        }

        private void BuildEnvironment()
        {
            for (int i = -14; i <= 14; i += 2)
            {
                if (groundPrefab != null)
                {
                    Instantiate(groundPrefab, new Vector3(i, -2f, 0f), Quaternion.identity, transform);
                }
            }

            if (movingPlatformPrefab != null)
            {
                Instantiate(movingPlatformPrefab, new Vector3(0f, 0.5f, 0f), Quaternion.identity, transform);
            }

            if (coinPrefab != null)
            {
                Instantiate(coinPrefab, new Vector3(-6f, 2.5f, 0f), Quaternion.identity, transform);
                Instantiate(coinPrefab, new Vector3(2f, 2.5f, 0f), Quaternion.identity, transform);
                Instantiate(coinPrefab, new Vector3(7f, 2.5f, 0f), Quaternion.identity, transform);
            }

            if (hazardPrefab != null)
            {
                Instantiate(hazardPrefab, new Vector3(4f, -1.4f, 0f), Quaternion.identity, transform);
            }
        }
    }
}
