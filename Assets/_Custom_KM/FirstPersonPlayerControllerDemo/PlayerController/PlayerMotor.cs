using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMotor : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform cameraTransform; // drag Main Camera (has CinemachineBrain) here

    [Header("Movement")]
    [SerializeField] private float walkSpeed = 5f;
    [SerializeField] private float sprintSpeed = 8f;
    [SerializeField] private float acceleration = 18f;

    [Header("Jump & Gravity")]
    [SerializeField] private float jumpHeight = 1.2f;
    [SerializeField] private float gravity = -24f;
    [SerializeField] private float groundedStickForce = -2f;

    private CharacterController controller;
    private PlayerControls controls;

    private Vector2 moveInput;
    private bool sprintHeld;
    private bool jumpPressed;

    private Vector3 horizontalVelocity;
    private float verticalVelocity;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        controls = new PlayerControls();

        controls.Player.Move.performed += ctx => moveInput = ctx.ReadValue<Vector2>();
        controls.Player.Move.canceled += _ => moveInput = Vector2.zero;

        controls.Player.Sprint.performed += _ => sprintHeld = true;
        controls.Player.Sprint.canceled += _ => sprintHeld = false;

        controls.Player.Jump.performed += _ => jumpPressed = true;
    }

    private void OnEnable() => controls.Enable();
    private void OnDisable() => controls.Disable();

    private void Update()
    {
        Move();
        jumpPressed = false;
    }

    private void Move()
    {
        bool grounded = controller.isGrounded;

        // Movement relative to camera facing (works for both FP and TP)
        Vector3 camForward = cameraTransform.forward;
        Vector3 camRight = cameraTransform.right;

        camForward.y = 0f;
        camRight.y = 0f;
        camForward.Normalize();
        camRight.Normalize();

        Vector3 inputDir = (camRight * moveInput.x + camForward * moveInput.y);
        inputDir = Vector3.ClampMagnitude(inputDir, 1f);

        float targetSpeed = sprintHeld ? sprintSpeed : walkSpeed;
        Vector3 targetHorizontal = inputDir * targetSpeed;

        horizontalVelocity = Vector3.MoveTowards(horizontalVelocity, targetHorizontal, acceleration * Time.deltaTime);

        if (grounded && verticalVelocity < 0f)
            verticalVelocity = groundedStickForce;

        if (grounded && jumpPressed)
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);

        verticalVelocity += gravity * Time.deltaTime;

        Vector3 finalMove = horizontalVelocity + Vector3.up * verticalVelocity;
        controller.Move(finalMove * Time.deltaTime);
    }
}
