using UnityEngine;

namespace TimeRewindGame.Core
{
    public class SceneSetupChecklist : MonoBehaviour
    {
        [TextArea(5, 25)]
        public string checklist = @"Setup steps for each Unity scene:
1. Add a Player object with PlayerController2D, Rigidbody2D, BoxCollider2D.
2. Add a Camera with CameraFollow2D and AudioListener.
3. Add a Canvas with HUD and pause UI.
4. Add ground tiles and colliders.
5. Add pickups, hazards, keys, and exit triggers.
6. Configure switches and door references.
7. Add enemies or boss and spawn points.
8. Test rewind flow with R and pause with Esc.";
    }
}
