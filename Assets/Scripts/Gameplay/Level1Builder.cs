using UnityEngine;
using TimeRewindGame.Core;
using TimeRewindGame.Player;

namespace TimeRewindGame.Gameplay
{
    public class Level1Builder : MonoBehaviour
    {
        [SerializeField] private GameObject playerPrefab;
        [SerializeField] private GameObject exitPrefab;
        [SerializeField] private GameObject coinPrefab;
        [SerializeField] private GameObject enemyPrefab;

        private void Start()
        {
            BuildLevel();
        }

        private void BuildLevel()
        {
            EnsureManager();

            if (FindObjectOfType<PlayerController2D>() == null)
            {
                var spawn = playerPrefab != null ? playerPrefab : CreateDefaultPlayer();
                Instantiate(spawn, new Vector3(-6f, 1f, 0f), Quaternion.identity);
            }

            var player = FindObjectOfType<PlayerController2D>();
            if (player != null)
            {
                var camera = Camera.main;
                if (camera == null)
                {
                    var cameraObject = new GameObject("Main Camera");
                    cameraObject.tag = "MainCamera";
                    cameraObject.transform.position = new Vector3(0f, 0f, -10f);
                    camera = cameraObject.AddComponent<Camera>();
                    camera.orthographic = true;
                    camera.orthographicSize = 6f;
                    cameraObject.AddComponent<AudioListener>();
                }

                var follow = camera.GetComponent<CameraFollow2D>();
                if (follow == null)
                {
                    follow = camera.gameObject.AddComponent<CameraFollow2D>();
                }

                follow.SetTarget(player.transform);
            }

            CreateGround();
            CreateExit();
            CreateCoins();
            CreateEnemy();
        }

        private void EnsureManager()
        {
            if (GameManager.Instance == null)
            {
                var managerObject = new GameObject("GameManager");
                var manager = managerObject.AddComponent<GameManager>();
                manager.Initialize(ScriptableObject.CreateInstance<GameConfig>());
            }
        }

        private GameObject CreateDefaultPlayer()
        {
            var player = new GameObject("Player");
            player.tag = "Player";
            var sprite = player.AddComponent<SpriteRenderer>();
            sprite.color = Color.cyan;
            player.AddComponent<Rigidbody2D>();
            var box = player.AddComponent<BoxCollider2D>();
            box.size = new Vector2(1f, 1f);
            player.AddComponent<PlayerController2D>();
            player.AddComponent<PlayerAnimationController>();
            return player;
        }

        private void CreateGround()
        {
            if (GameObject.Find("Ground") != null)
            {
                return;
            }

            var ground = new GameObject("Ground");
            ground.transform.position = new Vector3(0f, -2f, 0f);
            var box = ground.AddComponent<BoxCollider2D>();
            box.size = new Vector2(25f, 1f);
            var sr = ground.AddComponent<SpriteRenderer>();
            sr.color = new Color(0.24f, 0.28f, 0.22f, 1f);
        }

        private void CreateExit()
        {
            if (GameObject.Find("Exit") != null)
            {
                return;
            }

            var exit = new GameObject("Exit");
            exit.transform.position = new Vector3(9f, 0.5f, 0f);
            var box = exit.AddComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = new Vector2(1.25f, 1.25f);
            exit.AddComponent<LevelExit>();
        }

        private void CreateCoins()
        {
            var coinsRoot = GameObject.Find("Coins");
            if (coinsRoot == null)
            {
                coinsRoot = new GameObject("Coins");
            }

            for (int i = 0; i < 5; i++)
            {
                var coin = new GameObject("Coin_" + i);
                coin.transform.SetParent(coinsRoot.transform);
                coin.transform.position = new Vector3(-2f + i * 2f, 1.6f + (i % 2), 0f);
                var sr = coin.AddComponent<SpriteRenderer>();
                sr.color = Color.yellow;
                var box = coin.AddComponent<BoxCollider2D>();
                box.isTrigger = true;
                box.size = new Vector2(0.6f, 0.6f);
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
            var sr = enemy.AddComponent<SpriteRenderer>();
            sr.color = Color.red;
            enemy.AddComponent<BoxCollider2D>();
            enemy.AddComponent<EnemyPatrol>();
        }
    }
}
