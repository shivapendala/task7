using UnityEngine;

namespace TimeRewindGame.Core
{
    public static class EntityFactory
    {
        public static GameObject Spawn(GameObject prefab, Vector3 position, Quaternion rotation = default, Transform parent = null, string name = null)
        {
            if (prefab == null)
            {
                return null;
            }

            var instance = Object.Instantiate(prefab, position, rotation, parent);
            if (!string.IsNullOrEmpty(name))
            {
                instance.name = name;
            }

            return instance;
        }
    }
}
