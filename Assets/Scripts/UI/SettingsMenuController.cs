using UnityEngine;
using UnityEngine.UI;

namespace TimeRewindGame.UI
{
    public class SettingsMenuController : MonoBehaviour
    {
        [SerializeField] private Slider musicSlider;
        [SerializeField] private Slider sfxSlider;
        [SerializeField] private Toggle fullscreenToggle;
        [SerializeField] private Button backButton;

        private void Awake()
        {
            if (backButton != null)
            {
                backButton.onClick.AddListener(() => gameObject.SetActive(false));
            }

            if (fullscreenToggle != null)
            {
                fullscreenToggle.onValueChanged.AddListener(value => Screen.fullScreen = value);
            }
        }
    }
}
