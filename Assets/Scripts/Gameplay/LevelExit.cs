using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TimeRewindGame.Core;

namespace TimeRewindGame.Gameplay
{
    public class LevelExit : MonoBehaviour
    {
        [SerializeField] private string requiredKeyId = "LevelKey";
        [SerializeField] private bool requiresKey;
        [SerializeField] private string nextSceneName = "Level2";
        [SerializeField] private GameObject completionFx;

        public void SetNextScene(string sceneName)
        {
            nextSceneName = sceneName;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player"))
            {
                return;
            }

            if (requiresKey && Inventory.Instance != null && !Inventory.Instance.HasKey(requiredKeyId))
            {
                return;
            }

            if (GameManager.Instance != null)
            {
                GameManager.Instance.AddScore(200);
            }

            if (completionFx != null)
            {
                completionFx.SetActive(true);
            }

            StartCoroutine(CompleteLevelRoutine());
        }

        private IEnumerator CompleteLevelRoutine()
        {
            yield return new WaitForSeconds(0.8f);

            if (!string.IsNullOrEmpty(nextSceneName) && Application.CanStreamedLevelBeLoaded(nextSceneName))
            {
                SceneManager.LoadScene(nextSceneName);
            }
        }
    }
}
