using UnityEngine;
using UnityEngine.UI;
using TimeRewindGame.Core;

namespace TimeRewindGame.UI
{
    public class SettingsSceneBuilder : MonoBehaviour
    {
        [SerializeField] private string backSceneName = "MainMenu";

        private void Start()
        {
            BuildScene();
        }

        private void BuildScene()
        {
            var canvasGo = new GameObject("SettingsCanvas");
            canvasGo.transform.SetParent(transform, false);

            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasGo.AddComponent<CanvasScaler>();
            canvasGo.AddComponent<GraphicRaycaster>();

            var panel = new GameObject("SettingsPanel");
            panel.transform.SetParent(canvasGo.transform, false);

            var panelImage = panel.AddComponent<Image>();
            panelImage.color = new Color(0.09f, 0.10f, 0.14f, 1f);

            var rect = panel.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            var title = CreateText(panel.transform, "Settings", new Vector2(0f, 150f), 34, TextAnchor.MiddleCenter);
            title.color = Color.white;

            var musicSlider = CreateSlider(panel.transform, "Music Volume", new Vector2(0f, 70f), 0.7f);
            var sfxSlider = CreateSlider(panel.transform, "SFX Volume", new Vector2(0f, 10f), 0.9f);
            var fullscreenToggle = CreateToggle(panel.transform, "Fullscreen", new Vector2(0f, -60f), true);
            var backButton = CreateButton(panel.transform, "Back", new Vector2(0f, -140f));

            backButton.onClick.AddListener(() => SceneLoader.LoadMainMenu());
            fullscreenToggle.onValueChanged.AddListener(value => Screen.fullScreen = value);
            musicSlider.onValueChanged.AddListener(value => AudioListener.volume = value);
            sfxSlider.onValueChanged.AddListener(value => Debug.Log("SFX volume set to " + value));

            var label = CreateText(panel.transform, "Scene: Settings", new Vector2(0f, -200f), 18, TextAnchor.MiddleCenter);
            label.color = new Color(0.7f, 0.7f, 0.7f, 1f);
        }

        private GameObject CreateText(Transform parent, string text, Vector2 position, int fontSize, TextAnchor alignment)
        {
            var textGo = new GameObject(text + "Text");
            textGo.transform.SetParent(parent, false);

            var rect = textGo.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(300f, 50f);
            rect.anchoredPosition = position;

            var textComponent = textGo.AddComponent<Text>();
            textComponent.text = text;
            textComponent.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            textComponent.fontSize = fontSize;
            textComponent.alignment = alignment;
            textComponent.color = Color.white;

            return textGo;
        }

        private Slider CreateSlider(Transform parent, string label, Vector2 position, float value)
        {
            var row = new GameObject(label + "SliderRow");
            row.transform.SetParent(parent, false);

            var rowRect = row.AddComponent<RectTransform>();
            rowRect.anchorMin = new Vector2(0.5f, 0.5f);
            rowRect.anchorMax = new Vector2(0.5f, 0.5f);
            rowRect.sizeDelta = new Vector2(300f, 40f);
            rowRect.anchoredPosition = position;

            var labelText = CreateText(row.transform, label, new Vector2(-80f, 0f), 18, TextAnchor.MiddleLeft);
            labelText.GetComponent<RectTransform>().sizeDelta = new Vector2(140f, 40f);

            var sliderGo = new GameObject(label + "Slider");
            sliderGo.transform.SetParent(row.transform, false);

            var sliderRect = sliderGo.AddComponent<RectTransform>();
            sliderRect.anchorMin = new Vector2(0.5f, 0.5f);
            sliderRect.anchorMax = new Vector2(0.5f, 0.5f);
            sliderRect.sizeDelta = new Vector2(150f, 20f);
            sliderRect.anchoredPosition = new Vector2(90f, 0f);

            var slider = sliderGo.AddComponent<Slider>();
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value = value;

            var fill = new GameObject("Fill Area");
            fill.transform.SetParent(sliderGo.transform, false);
            var fillRect = fill.AddComponent<RectTransform>();
            fillRect.anchorMin = new Vector2(0f, 0.25f);
            fillRect.anchorMax = new Vector2(1f, 0.75f);
            fillRect.offsetMin = new Vector2(6f, 0f);
            fillRect.offsetMax = new Vector2(-6f, 0f);

            var fillImage = fill.AddComponent<Image>();
            fillImage.color = new Color(0.25f, 0.55f, 1f, 1f);

            var handle = new GameObject("Handle Slide Area");
            handle.transform.SetParent(sliderGo.transform, false);
            var handleRect = handle.AddComponent<RectTransform>();
            handleRect.anchorMin = new Vector2(0f, 0f);
            handleRect.anchorMax = new Vector2(1f, 1f);
            handleRect.offsetMin = new Vector2(0f, 0f);
            handleRect.offsetMax = new Vector2(0f, 0f);

            var handleImage = handle.AddComponent<Image>();
            handleImage.color = Color.white;
            slider.targetGraphic = handleImage;
            slider.fillRect = fillRect;
            slider.handleRect = handleRect;

            return slider;
        }

        private Toggle CreateToggle(Transform parent, string label, Vector2 position, bool value)
        {
            var row = new GameObject(label + "ToggleRow");
            row.transform.SetParent(parent, false);

            var rect = row.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(240f, 40f);
            rect.anchoredPosition = position;

            var labelText = CreateText(row.transform, label, new Vector2(-50f, 0f), 18, TextAnchor.MiddleLeft);
            labelText.GetComponent<RectTransform>().sizeDelta = new Vector2(150f, 40f);

            var toggleGo = new GameObject(label + "Toggle");
            toggleGo.transform.SetParent(row.transform, false);

            var toggleRect = toggleGo.AddComponent<RectTransform>();
            toggleRect.anchorMin = new Vector2(0.5f, 0.5f);
            toggleRect.anchorMax = new Vector2(0.5f, 0.5f);
            toggleRect.sizeDelta = new Vector2(24f, 24f);
            toggleRect.anchoredPosition = new Vector2(80f, 0f);

            var toggleImage = toggleGo.AddComponent<Image>();
            toggleImage.color = new Color(0.22f, 0.22f, 0.22f, 1f);

            var toggle = toggleGo.AddComponent<Toggle>();
            toggle.isOn = value;
            toggle.targetGraphic = toggleImage;
            toggle.graphic = toggleImage;

            return toggle;
        }

        private Button CreateButton(Transform parent, string label, Vector2 position)
        {
            var buttonGo = new GameObject(label + "Button");
            buttonGo.transform.SetParent(parent, false);

            var rect = buttonGo.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(220f, 52f);
            rect.anchoredPosition = position;

            var image = buttonGo.AddComponent<Image>();
            image.color = new Color(0.25f, 0.45f, 0.85f, 1f);

            var button = buttonGo.AddComponent<Button>();
            button.targetGraphic = image;

            var textGo = new GameObject("Label");
            textGo.transform.SetParent(buttonGo.transform, false);
            var textRect = textGo.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;

            var text = textGo.AddComponent<Text>();
            text.text = label;
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.fontSize = 18;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;

            return button;
        }
    }
}
