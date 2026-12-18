using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputHandler : MonoBehaviour
{
    public Vector2 MoveInput { get; private set; }
    public bool SprintHeld { get; private set; }

    public event Action JumpPressed;
    public event Action CrouchPressed;

    private InputAction moveAction;
    private InputAction sprintAction;
    private InputAction jumpAction;
    private InputAction crouchAction;

    private void Awake()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        sprintAction = InputSystem.actions.FindAction("Sprint");
        jumpAction = InputSystem.actions.FindAction("Jump");
        crouchAction = InputSystem.actions.FindAction("Crouch");
    }

    private void OnEnable()
    {
        moveAction.performed += OnMove;
        moveAction.canceled += OnMove;

        sprintAction.performed += OnSprint;
        sprintAction.canceled += OnSprint;

        jumpAction.performed += OnJump;

        crouchAction.performed += OnCrouch;
    }

    private void OnDisable()
    {
		moveAction.performed -= OnMove;
		moveAction.canceled -= OnMove;

		sprintAction.performed -= OnSprint;
		sprintAction.canceled -= OnSprint;

		jumpAction.performed -= OnJump;

		crouchAction.performed -= OnCrouch;
	}

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void OnMove(InputAction.CallbackContext context)
    {
        MoveInput = context.ReadValue<Vector2>();
    }

    private void OnSprint(InputAction.CallbackContext context)
    {
        SprintHeld = context.ReadValueAsButton();
    }

    private void OnJump(InputAction.CallbackContext context)
    {
        JumpPressed?.Invoke();
    }

    private void OnCrouch(InputAction.CallbackContext context)
    {
        CrouchPressed?.Invoke();
    }
}
