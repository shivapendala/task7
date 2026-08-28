using UnityEngine;
using UnityEngine.UI;

namespace TimeRewindGame.Core
{
    public class DialogueSystem : MonoBehaviour
    {
        [SerializeField] private Text dialogueText;
        [SerializeField] private GameObject dialoguePanel;

        public void ShowMessage(string message)
        {
            if (dialoguePanel != null)
            {
                dialoguePanel.SetActive(true);
            }

            if (dialogueText != null)
            {
                dialogueText.text = message;
            }
        }

        public void HideMessage()
        {
            if (dialoguePanel != null)
            {
                dialoguePanel.SetActive(false);
            }
        }
    }
}
