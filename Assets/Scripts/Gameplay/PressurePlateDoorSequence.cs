using UnityEngine;

namespace TimeRewindGame.Gameplay
{
    public class PressurePlateDoorSequence : MonoBehaviour
    {
        [SerializeField] private PressurePlate plate;
        [SerializeField] private Door door;
        [SerializeField] private bool sequenceComplete;

        private void Update()
        {
            if (plate == null || door == null)
            {
                return;
            }

            if (plate.Activated)
            {
                sequenceComplete = true;
                door.SetOpen(true);
            }
            else if (sequenceComplete)
            {
                door.SetOpen(false);
            }
        }
    }
}
