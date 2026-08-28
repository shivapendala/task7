using System.Collections.Generic;
using UnityEngine;

namespace TimeRewindGame.Core
{
    public class ObjectPool : MonoBehaviour
    {
        [SerializeField] private GameObject prefab;
        [SerializeField] private int initialSize = 8;

        private readonly Queue<GameObject> pool = new Queue<GameObject>();

        private void Awake()
        {
            for (int i = 0; i < initialSize; i++)
            {
                CreateInstance();
            }
        }

        private void CreateInstance()
        {
            var instance = Instantiate(prefab, transform);
            instance.SetActive(false);
            pool.Enqueue(instance);
        }

        public GameObject Get()
        {
            if (pool.Count == 0)
            {
                CreateInstance();
            }

            var item = pool.Dequeue();
            item.SetActive(true);
            return item;
        }

        public void Return(GameObject item)
        {
            if (item == null)
            {
                return;
            }

            item.SetActive(false);
            item.transform.SetParent(transform);
            pool.Enqueue(item);
        }
    }
}
