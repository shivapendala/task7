using System.Collections.Generic;
using UnityEngine;

namespace TimeRewindGame.Core
{
    public class SaveSlotSystem : MonoBehaviour
    {
        private readonly Dictionary<int, SaveData> saves = new Dictionary<int, SaveData>();

        public void SaveSlot(int slotIndex, SaveData data)
        {
            saves[slotIndex] = data;
            SaveSystem.Save(data);
        }

        public bool TryLoadSlot(int slotIndex, out SaveData data)
        {
            if (saves.TryGetValue(slotIndex, out data))
            {
                return true;
            }

            data = SaveSystem.Load();
            saves[slotIndex] = data;
            return true;
        }
    }
}
