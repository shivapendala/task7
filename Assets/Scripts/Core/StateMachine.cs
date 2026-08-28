using UnityEngine;

namespace TimeRewindGame.Core
{
    public abstract class StateMachine : MonoBehaviour
    {
        protected string CurrentStateName { get; private set; }

        public void ChangeState(string stateName)
        {
            CurrentStateName = stateName;
            Debug.Log("State changed to: " + stateName);
        }
    }
}
