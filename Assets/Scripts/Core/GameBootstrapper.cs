using System;
using UnityEngine;

namespace TimeRewindGame.Core
{
    public class GameBootstrapper : MonoBehaviour
    {
        [SerializeField] private GameConfig config;
        [SerializeField] private GameManager manager;

        private void Awake()
        {
            if (FindObjectsOfType<GameBootstrapper>().Length > 1)
            {
                Destroy(gameObject);
                return;
            }

            DontDestroyOnLoad(gameObject);

            if (config == null)
            {
                config = ScriptableObject.CreateInstance<GameConfig>();
            }

            if (manager == null)
            {
                manager = FindObjectOfType<GameManager>();
            }

            if (manager == null)
            {
                var gameObjectInstance = new GameObject("GameManager");
                manager = gameObjectInstance.AddComponent<GameManager>();
            }

            manager.Initialize(config);
        }
    }
}
