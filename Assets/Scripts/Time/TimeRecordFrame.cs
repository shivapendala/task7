using System;
using UnityEngine;

namespace TimeRewindGame.Time
{
    [Serializable]
    public class TimeRecordFrame
    {
        public Vector3 position;
        public Vector3 velocity;
        public float rotation;
        public float recordedAt;
        public int health;
        public bool active;
    }
}
