using UnityEngine;

namespace TimeRewindGame.Gameplay
{
    public class PuzzleDoorLock : MonoBehaviour
    {
        [SerializeField] private string requiredKeyId = "LevelKey";
        [SerializeField] private bool unlocked;
        [SerializeField] private Door associatedDoor;

        public bool IsUnlocked => unlocked;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player"))
            {
                return;
            }

            if (Inventory.Instance != null && Inventory.Instance.HasKey(requiredKeyId))
            {
                unlocked = true;
                if (associatedDoor != null)
                {
                    associatedDoor.SetOpen(true);
                }
            }
        }
    }
}
