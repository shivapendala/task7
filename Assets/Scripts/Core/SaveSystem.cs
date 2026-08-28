using System;
using System.IO;
using UnityEngine;

namespace TimeRewindGame.Core
{
    [Serializable]
    public class SaveData
    {
        public int highScore;
        public int levelUnlocked;
        public int totalCoins;
        public int totalEnergy;
        public string lastCheckpoint;
        public string lastSceneName;
    }

    public static class SaveSystem
    {
        private const string FileName = "rewind-save.json";

        public static void Save(SaveData data)
        {
            string path = Path.Combine(Application.persistentDataPath, FileName);
            File.WriteAllText(path, JsonUtility.ToJson(data, true));
        }

        public static SaveData Load()
        {
            string path = Path.Combine(Application.persistentDataPath, FileName);

            if (!File.Exists(path))
            {
                return new SaveData();
            }

            string json = File.ReadAllText(path);
            return JsonUtility.FromJson<SaveData>(json);
        }
    }
}
