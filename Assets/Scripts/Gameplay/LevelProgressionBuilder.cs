using UnityEngine;
using UnityEngine.SceneManagement;
using TimeRewindGame.Core;
using TimeRewindGame.Player;

namespace TimeRewindGame.Gameplay
{
    public class LevelProgressionBuilder : MonoBehaviour
    {
        private void Start()
        {
            BuildLevel();
        }

        private void BuildLevel()
        {
            EnsureGameManager();
            CreateGround();
            CreatePlayer();
            CreateExit();
            CreateCollectibles();
            CreateEnemy();
        }

        private void EnsureGameManager()
        {
            if (GameManager.Instance == null)
            {
                var managerObject = new GameObject("GameManager");
                var gameManager = managerObject.AddComponent<GameManager>();
                gameManager.Initialize(ScriptableObject.CreateInstance<GameConfig>());
            }
        }

        private void CreateGround()
        {
            if (GameObject.Find("Ground") != null)
            {
                return;
            }

            var ground = new GameObject("Ground");
            ground.transform.position = new Vector3(0f, -2.5f, 0f);

            var sprite = ground.AddComponent<SpriteRenderer>();
            sprite.color = new Color(0.24f, 0.29f, 0.22f, 1f);

            var collider = ground.AddComponent<BoxCollider2D>();
            collider.size = new Vector2(25f, 1f);
        }

        private void CreatePlayer()
        {
            if (FindObjectOfType<PlayerController2D>() != null)
            {
                return;
            }

            var player = new GameObject("Player");
            player.tag = "Player";
            player.transform.position = new Vector3(-6f, 1f, 0f);

            var sprite = player.AddComponent<SpriteRenderer>();
            sprite.color = Color.cyan;

            player.AddComponent<Rigidbody2D>();
            var collider = player.AddComponent<BoxCollider2D>();
            collider.size = new Vector2(1f, 1f);

            player.AddComponent<PlayerController2D>();
            player.AddComponent<PlayerAnimationController>();

            var cameraObject = Camera.main ?? CreateCamera();
            var follow = cameraObject.GetComponent<CameraFollow2D>();
            if (follow == null)
            {
                follow = cameraObject.gameObject.AddComponent<CameraFollow2D>();
            }

            follow.SetTarget(player.transform);
        }

        private Camera CreateCamera()
        {
            var cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = new Vector3(0f, 0f, -10f);
            var camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 6f;
            cameraObject.AddComponent<AudioListener>();
            return camera;
        }

        private void CreateExit()
        {
            if (GameObject.Find("ExitZone") != null)
            {
                return;
            }

            var exit = new GameObject("ExitZone");
            exit.transform.position = new Vector3(9f, 0.5f, 0f);

            var collider = exit.AddComponent<BoxCollider2D>();
            collider.isTrigger = true;
            collider.size = new Vector2(1.5f, 1.5f);

            var levelExit = exit.AddComponent<LevelExit>();
            levelExit.SetNextScene(GetNextScene());
        }

        private void CreateCollectibles()
        {
            var root = GameObject.Find("Collectibles");
            if (root == null)
            {
                root = new GameObject("Collectibles");
            }

            for (int i = 0; i < 5; i++)
            {
                var coin = new GameObject("Coin_" + i);
                coin.transform.SetParent(root.transform);
                coin.transform.position = new Vector3(-2f + i * 2f, 1.5f + (i % 2), 0f);

                var sprite = coin.AddComponent<SpriteRenderer>();
                sprite.color = Color.yellow;

                var collider = coin.AddComponent<BoxCollider2D>();
                collider.isTrigger = true;
                collider.size = new Vector2(0.6f, 0.6f);

                coin.AddComponent<CoinPickup>();
            }
        }

        private void CreateEnemy()
        {
            if (GameObject.Find("Enemy") != null)
            {
                return;
            }

            var enemy = new GameObject("Enemy");
            enemy.transform.position = new Vector3(2.5f, 0.5f, 0f);

            var sprite = enemy.AddComponent<SpriteRenderer>();
            sprite.color = Color.red;

            enemy.AddComponent<BoxCollider2D>();
            enemy.AddComponent<EnemyPatrol>();
        }

        private string GetNextScene()
        {
            var current = SceneManager.GetActiveScene().name;

            if (current == "Level1") return "Level2";
            if (current == "Level2") return "Level3";
            if (current == "Level3") return "BossArena";
            if (current == "BossArena") return "MainMenu";

            return "Level2";
        }
    }
}
