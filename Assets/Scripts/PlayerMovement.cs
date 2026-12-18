using System;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float walkSpeed = 2f;
    [SerializeField] private float runSpeed = 5f;
    [SerializeField] private float crouchSpeed = 1.2f;
    [SerializeField] private float rotationSpeed = 10f;

    [Header("Jump and gravity")]
    [SerializeField] private float jumpHeight = 1.2f;
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private float jumpDelay = 0.2f; 

    [Header("Crouch")]
    [SerializeField] private float crouchHeight = 1.2f;

    [Header("References")]
    [SerializeField] private PlayerInputHandler input;
    [SerializeField] private Transform cameraTransform; 

    private CharacterController controller;
    private float verticalVelocity;
    private float standingHeight;
    private float jumpTimer = -1f;

    public float CurrentSpeed { get; private set; }
    public bool IsCrouching { get; private set; }
    public bool IsGrounded => controller.isGrounded;
    public float VerticalVelocity => verticalVelocity;

    public event Action JumpStarted;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        standingHeight = controller.height;
    }

    private void OnEnable()
    {
        input.JumpPressed += OnJumpPressed;
        input.CrouchPressed += OnCrouchPressed;
    }

    private void OnDisable()
    {
        input.JumpPressed -= OnJumpPressed;
        input.CrouchPressed -= OnCrouchPressed;
    }

    private void Update()
    {
        Vector3 moveDirection = GetMoveDirection();
        float targetSpeed = GetTargetSpeed();
        CurrentSpeed = moveDirection.magnitude * targetSpeed;


        RotateTowards(moveDirection);
        UpdateJumpPreparation();
        ApplyGravity();

        Vector3 velocity = moveDirection * targetSpeed;

        controller.Move(velocity * Time.deltaTime);
    }

    private Vector3 GetMoveDirection()
    {
        Vector2 inputValue = input.MoveInput;
        
        Vector3 forward = cameraTransform.forward;
        forward.y = 0f;
        forward.Normalize();

        Vector3 right = cameraTransform.right;
        right.y = 0f;
        right.Normalize();

        Vector3 direction = forward * inputValue.y + right * inputValue.x;
        return Vector3.ClampMagnitude(direction, 1f);
    }

    private float GetTargetSpeed()
    {
        if (IsCrouching) return crouchSpeed;

        if (input.SprintHeld) return runSpeed;

        return walkSpeed;
    }

    private void RotateTowards(Vector3 direction)
    {   if (direction == Vector3.zero) return;

        Quaternion transformRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, transformRotation, rotationSpeed * Time.deltaTime);
    }

    private void OnJumpPressed()
    {
        jumpTimer = jumpDelay;
        JumpStarted?.Invoke();
    }

    private void UpdateJumpPreparation()
    {
        if (IsGrounded || jumpTimer > 2) return;

        jumpTimer -= Time.deltaTime;

        if (jumpTimer < 0)
        {
            verticalVelocity = (float)Math.Sqrt(jumpHeight * -2f * gravity);
        }
    }

    private void ApplyGravity()
    {
        if (IsGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
        verticalVelocity += gravity * Time.deltaTime;
    }

    private void OnCrouchPressed()
    {
        IsCrouching = !IsCrouching;

        float newHeight = IsCrouching ? crouchHeight : controller.height;

    }
}
