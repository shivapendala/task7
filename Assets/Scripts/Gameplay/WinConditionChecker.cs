using UnityEngine;
using UnityEngine.SceneManagement;

namespace TimeRewindGame.Gameplay
{
    public class WinConditionChecker : MonoBehaviour
    {
        [SerializeField] private string nextSceneName = "MainMenu";
        [SerializeField] private bool victory;

        public void CheckWinCondition(bool hasKey, bool hasEnergy, bool hasCoins)
        {
            if (hasKey && hasEnergy && hasCoins)
            {
                victory = true;
                SceneManager.LoadScene(nextSceneName);
            }
        }
    }
}
