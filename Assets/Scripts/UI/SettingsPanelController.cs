using UnityEngine;
using UnityEngine.UI;

namespace TimeRewindGame.UI
{
    public class SettingsPanelController : MonoBehaviour
    {
        [SerializeField] private Slider musicSlider;
        [SerializeField] private Slider sfxSlider;
        [SerializeField] private Toggle fullscreenToggle;
        [SerializeField] private Dropdown qualityDropdown;
        [SerializeField] private Button applyButton;

        private void Awake()
        {
            if (applyButton != null)
            {
                applyButton.onClick.AddListener(ApplySettings);
            }
        }

        public void ApplySettings()
        {
            if (fullscreenToggle != null)
            {
                Screen.fullScreen = fullscreenToggle.isOn;
            }

            if (qualityDropdown != null)
            {
                QualitySettings.SetQualityLevel(qualityDropdown.value, true);
            }
        }
    }
}
