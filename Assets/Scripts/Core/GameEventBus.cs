using System;
using UnityEngine;

namespace TimeRewindGame.Core
{
    public static class GameEventBus
    {
        public static event Action<string> OnLevelCompleted;
        public static event Action<string> OnPlayerDamaged;
        public static event Action<string> OnPickupCollected;

        public static void RaiseLevelCompleted(string levelName)
        {
            OnLevelCompleted?.Invoke(levelName);
        }

        public static void RaisePlayerDamaged(string damageSource)
        {
            OnPlayerDamaged?.Invoke(damageSource);
        }

        public static void RaisePickupCollected(string pickupName)
        {
            OnPickupCollected?.Invoke(pickupName);
        }
    }
}
