using UnityEngine;

public class PlayerAnimator : MonoBehaviour
{
    [SerializeField] private Animator animator;  
    [SerializeField] private PlayerMovement movement;
    [SerializeField] private float speedSmoothTime = 0.1f;

    private void OnEnable()
    {
        movement.JumpStarted += OnJumpStarted;
    }

    private void OnDisable()
    {
		movement.JumpStarted -= OnJumpStarted;
	}

    private void Update()
    {
        animator.SetFloat("Speed", movement.CurrentSpeed, speedSmoothTime, Time.deltaTime);
        animator.SetFloat("VerticalVelocity", movement.VerticalVelocity);
		animator.SetBool("IsCrouching", movement.IsCrouching);
		animator.SetBool("IsGrounded", false);

	}

    private void OnJumpStarted()
    {
        animator.SetTrigger("IsJumping");
    }
}
