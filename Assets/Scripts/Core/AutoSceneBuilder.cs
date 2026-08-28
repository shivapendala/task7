using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace TimeRewindGame.Core
{
    public class AutoSceneBuilder : MonoBehaviour
    {
        [SerializeField] private bool buildOnStart = true;
        [SerializeField] private GameObject playerPrefab;
        [SerializeField] private Camera mainCamera;

        private void Start()
        {
            if (!buildOnStart)
            {
                return;
            }

            EnsureSingleton<GameManager>();
            EnsureSingleton<AudioManager>();
            EnsureSingleton<Inventory>();
            EnsureCanvas();
            EnsurePlayer();
            EnsureCamera();
            EnsureEventSystem();
        }

        private static void EnsureSingleton<T>() where T : MonoBehaviour
        {
            if (FindObjectOfType<T>() != null)
            {
                return;
            }

            var go = new GameObject(typeof(T).Name);
            go.AddComponent<T>();
        }

        private void EnsureCanvas()
        {
            if (FindObjectOfType<Canvas>() != null)
            {
                return;
            }

            var canvas = new GameObject("Canvas");
            canvas.AddComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.AddComponent<CanvasScaler>();
            canvas.AddComponent<GraphicRaycaster>();

            var panel = new GameObject("HUD");
            panel.transform.SetParent(canvas.transform);
            var image = panel.AddComponent<Image>();
            image.color = new Color(0f, 0f, 0f, 0.15f);
            var rect = panel.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            var text = new GameObject("Label");
            text.transform.SetParent(panel.transform);
            var textComponent = text.AddComponent<Text>();
            textComponent.text = "Time Rewind";
            textComponent.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            textComponent.fontSize = 24;
            textComponent.alignment = TextAnchor.MiddleCenter;
            textComponent.color = Color.white;
            var textRect = text.GetComponent<RectTransform>();
            textRect.anchorMin = new Vector2(0.5f, 0.5f);
            textRect.anchorMax = new Vector2(0.5f, 0.5f);
            textRect.sizeDelta = new Vector2(220f, 60f);
        }

        private void EnsurePlayer()
        {
            if (FindObjectOfType<Player.PlayerController2D>() != null)
            {
                return;
            }

            var root = new GameObject("Player");
            root.tag = "Player";
            root.transform.position = new Vector3(0f, 1f, 0f);
            var sprite = root.AddComponent<SpriteRenderer>();
            sprite.color = Color.cyan;
            root.AddComponent<Rigidbody2D>();
            root.AddComponent<BoxCollider2D>();
            root.AddComponent<Player.PlayerController2D>();
            root.AddComponent<Player.PlayerAnimationController>();
        }

        private void EnsureCamera()
        {
            if (Camera.main != null)
            {
                var camera = Camera.main;
                if (camera.GetComponent<Player.CameraFollow2D>() == null)
                {
                    camera.gameObject.AddComponent<Player.CameraFollow2D>();
                }

                var player = FindObjectOfType<Player.PlayerController2D>();
                if (player != null)
                {
                    camera.GetComponent<Player.CameraFollow2D>().SetTarget(player.transform);
                }

                return;
            }

            var cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = new Vector3(0f, 0f, -10f);
            var cam = cameraObject.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 6f;
            cameraObject.AddComponent<AudioListener>();
            cameraObject.AddComponent<Player.CameraFollow2D>();
        }

        private void EnsureEventSystem()
        {
            if (FindObjectOfType<EventSystem>() != null)
            {
                return;
            }

            var eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<StandaloneInputModule>();
        }
    }
}
