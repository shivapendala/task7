using UnityEngine;

namespace TimeRewindGame.Player
{
    public class PlayerAnimationController : MonoBehaviour
    {
        [SerializeField] private PlayerController2D controller;
        [SerializeField] private Animator animator;

        private void Awake()
        {
            if (controller == null)
            {
                controller = GetComponent<PlayerController2D>();
            }

            if (animator == null)
            {
                animator = GetComponent<Animator>();
            }
        }

        private void Update()
        {
            if (controller == null || animator == null)
            {
                return;
            }

            animator.SetFloat("Speed", Mathf.Abs(controller.Velocity.x));
            animator.SetBool("Grounded", controller.IsGrounded);
            animator.SetFloat("VerticalVelocity", controller.Velocity.y);
        }
    }
}
