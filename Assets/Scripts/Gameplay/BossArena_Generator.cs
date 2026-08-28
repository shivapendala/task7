using UnityEngine;

namespace TimeRewindGame.Gameplay
{
    public class BossArena_Generator : MonoBehaviour
    {
        [SerializeField] private GameObject groundPrefab;
        [SerializeField] private GameObject bossPrefab;
        [SerializeField] private GameObject exitPrefab;
        [SerializeField] private GameObject hazardPrefab;

        private void Start()
        {
            BuildEnvironment();
        }

        private void BuildEnvironment()
        {
            for (int i = -18; i <= 18; i += 2)
            {
                if (groundPrefab != null)
                {
                    Instantiate(groundPrefab, new Vector3(i, -2.5f, 0f), Quaternion.identity, transform);
                }
            }

            if (hazardPrefab != null)
            {
                Instantiate(hazardPrefab, new Vector3(-4f, -1.6f, 0f), Quaternion.identity, transform);
                Instantiate(hazardPrefab, new Vector3(4f, -1.6f, 0f), Quaternion.identity, transform);
            }

            if (bossPrefab != null)
            {
                Instantiate(bossPrefab, new Vector3(7f, -0.5f, 0f), Quaternion.identity, transform);
            }

            if (exitPrefab != null)
            {
                Instantiate(exitPrefab, new Vector3(12f, 0.5f, 0f), Quaternion.identity, transform);
            }
        }
    }
}
