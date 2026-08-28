using UnityEngine;

namespace TimeRewindGame.Gameplay
{
    public class BossEnemy : EnemyBase
    {
        [SerializeField] private int maxPhaseHealth = 10;
        [SerializeField] private float phaseShiftInterval = 4f;
        [SerializeField] private float phaseTimer;

        protected override void Update()
        {
            phaseTimer += Time.deltaTime;
            if (phaseTimer >= phaseShiftInterval)
            {
                phaseTimer = 0f;
                moveSpeed *= 1.2f;
            }

            base.Update();
        }
    }
}
