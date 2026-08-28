using UnityEngine;
using UnityEngine.UI;
using TimeRewindGame.Core;

namespace TimeRewindGame.UI
{
    public class MainMenuController : MonoBehaviour
    {
        [SerializeField] private Button startButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button quitButton;

        private void Awake()
        {
            EnsureButtons();

            if (startButton != null)
            {
                startButton.onClick.RemoveAllListeners();
                startButton.onClick.AddListener(() => SceneLoader.LoadLevel(1));
            }

            if (settingsButton != null)
            {
                settingsButton.onClick.RemoveAllListeners();
                settingsButton.onClick.AddListener(() => SceneLoader.LoadSettings());
            }

            if (quitButton != null)
            {
                quitButton.onClick.RemoveAllListeners();
                quitButton.onClick.AddListener(Application.Quit);
            }
        }

        private void EnsureButtons()
        {
            if (startButton == null)
            {
                var canvas = GetComponentInChildren<Canvas>();
                if (canvas == null)
                {
                    var canvasGo = new GameObject("MainMenuCanvas");
                    canvasGo.transform.SetParent(transform);
                    canvas = canvasGo.AddComponent<Canvas>();
                    canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                    canvasGo.AddComponent<CanvasScaler>();
                    canvasGo.AddComponent<GraphicRaycaster>();
                }

                var panel = new GameObject("Panel");
                panel.transform.SetParent(canvas.transform, false);
                var rect = panel.AddComponent<RectTransform>();
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.one;
                rect.offsetMin = Vector2.zero;
                rect.offsetMax = Vector2.zero;

                var image = panel.AddComponent<Image>();
                image.color = new Color(0.08f, 0.09f, 0.12f, 1f);

                var startGo = CreateButton(panel.transform, "Start", new Vector2(0f, 60f));
                var settingsGo = CreateButton(panel.transform, "Settings", new Vector2(0f, 0f));
                var quitGo = CreateButton(panel.transform, "Quit", new Vector2(0f, -60f));

                startButton = startGo.GetComponent<Button>();
                settingsButton = settingsGo.GetComponent<Button>();
                quitButton = quitGo.GetComponent<Button>();
            }
        }

        private GameObject CreateButton(Transform parent, string label, Vector2 anchoredPosition)
        {
            var buttonGo = new GameObject(label + "Button");
            buttonGo.transform.SetParent(parent, false);
            var rect = buttonGo.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(220f, 48f);
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = anchoredPosition;

            var image = buttonGo.AddComponent<Image>();
            image.color = new Color(0.18f, 0.38f, 0.78f, 1f);

            var button = buttonGo.AddComponent<Button>();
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
            text.fontSize = 20;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;

            return buttonGo;
        }
    }
}
