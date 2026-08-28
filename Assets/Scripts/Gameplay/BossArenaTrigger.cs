using UnityEngine;

namespace TimeRewindGame.Gameplay
{
    public class BossArenaTrigger : MonoBehaviour
    {
        [SerializeField] private GameObject bossPrefab;
        [SerializeField] private GameObject bossDoor;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player"))
            {
                return;
            }

            if (bossPrefab != null)
            {
                Instantiate(bossPrefab, transform.position + new Vector3(6f, 0f, 0f), Quaternion.identity);
            }

            if (bossDoor != null)
            {
                bossDoor.SetActive(false);
            }
        }
    }
}
