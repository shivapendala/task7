using UnityEngine;

namespace TimeRewindGame.Core
{
    public static class ProjectSettingsBridge
    {
        public static void ApplyQuality(int qualityIndex)
        {
            QualitySettings.SetQualityLevel(qualityIndex, true);
        }

        public static void ApplyResolution(int width, int height, bool fullScreen)
        {
            Screen.SetResolution(width, height, fullScreen);
        }
    }
}
