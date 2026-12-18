using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private Transform playerCamera;
    [SerializeField] private float walkSpeed = 5f;
    [SerializeField] private float sprintSpeed = 9f;
    [SerializeField] private float crouchSpeed = 2.5f;
    [SerializeField] private float lookSensitivity = 0.1f;
    [SerializeField] private float jumpHeight = 1.2f;
    [SerializeField] private float gravity = -20f;
    [SerializeField] private float crouchHeight = 1f;
    [SerializeField] private float crouchCameraSpeed = 10f;

    private CharacterController controller;
    private InputAction moveAction;
    private InputAction lookAction;
    private InputAction jumpAction;
    private InputAction sprintAction;
    private InputAction crouchAction;
    private float pitch;
    private float verticalSpeed;

    private bool isCrouching;
    private float standingHeight;
    private Vector3 standingCenter;
    private float standingCameraY;
    private float crouchCameraY;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        moveAction = InputSystem.actions.FindAction("Player/Move");
        lookAction = InputSystem.actions.FindAction("Player/Look");
        jumpAction = InputSystem.actions.FindAction("Player/Jump");
        sprintAction = InputSystem.actions.FindAction("Player/Sprint");
        crouchAction = InputSystem.actions.FindAction("Player/Crouch");

        standingHeight = controller.height;
        standingCenter = controller.center;
        standingCameraY = playerCamera.localPosition.y;
        crouchCameraY = standingCameraY - (standingHeight - crouchHeight);
    }

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        HandleLook();
        HandleCrouch();
        HandleMovement();
    }

    void HandleLook()
    {
        Vector2 look = lookAction.ReadValue<Vector2>() * lookSensitivity;
        transform.Rotate(0f, look.x, 0f);
        pitch = Mathf.Clamp(pitch - look.y, -80f, 80f);
        playerCamera.localEulerAngles = new Vector3(pitch, 0f, 0f);
    }

    void HandleCrouch()
    {
        if (crouchAction.WasPressedThisFrame())
        {
            if (!isCrouching)
                SetCrouch(true);
            else if (CanStandUp())
                SetCrouch(false);
        }

        Vector3 camPos = playerCamera.localPosition;
        float targetY = isCrouching ? crouchCameraY : standingCameraY;
        camPos.y = Mathf.Lerp(camPos.y, targetY, crouchCameraSpeed * Time.deltaTime);
        playerCamera.localPosition = camPos;
    }

    void SetCrouch(bool crouch)
    {
        isCrouching = crouch;
        float newHeight = crouch ? crouchHeight : standingHeight;

        controller.height = newHeight;
        controller.center = standingCenter + Vector3.up * ((newHeight - standingHeight) / 2f);
    }

    bool CanStandUp()
    {
        Vector3 feet = transform.TransformPoint(controller.center) - Vector3.up * (controller.height / 2f);
        float r = controller.radius;
        Vector3 origin = feet + Vector3.up * r;
        float distance = standingHeight - 2f * r;
        return !Physics.SphereCast(origin, r * 0.95f, Vector3.up, out _, distance,
                                   ~0, QueryTriggerInteraction.Ignore);
    }

    void HandleMovement()
    {
        Vector2 input = moveAction.ReadValue<Vector2>();

        bool canSprint = sprintAction.IsPressed() && input.y > 0f && !isCrouching;
        float speed = isCrouching ? crouchSpeed : (canSprint ? sprintSpeed : walkSpeed);

        Vector3 velocity = (transform.right * input.x + transform.forward * input.y) * speed;

        if (controller.isGrounded && verticalSpeed < 0f)
            verticalSpeed = -2f;
        if (controller.isGrounded && !isCrouching && jumpAction.WasPressedThisFrame())
            verticalSpeed = Mathf.Sqrt(-2f * gravity * jumpHeight);
        verticalSpeed += gravity * Time.deltaTime;
        velocity.y = verticalSpeed;
        controller.Move(velocity * Time.deltaTime);
    }
}