using UnityEngine;
using UnityEngine.InputSystem;

public class Shooter : MonoBehaviour
{
    [SerializeField] private Rigidbody bullet;
    [SerializeField] private float power = 1500f;
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float lookSpeed = 120f;
    [SerializeField] private float minPitch = -80f;
    [SerializeField] private float maxPitch = 80f;

    private InputAction moveAction;
    private InputAction attackAction;
    private InputAction lookAction;

    private float yaw;
    private float pitch;

    void Awake()
    {
        moveAction = InputSystem.actions.FindAction("Player/Move");
        attackAction = InputSystem.actions.FindAction("Player/Attack");
        lookAction = InputSystem.actions.FindAction("Player/Look");

        Vector3 initialEuler = transform.eulerAngles;
        yaw = initialEuler.y;
        pitch = NormalizeAngle(initialEuler.x);
    }

    void Update()
    {
        HandleLook();
        HandleMovement();
        HandleAttack();
    }

    private void HandleLook()
    {
        if (lookAction == null) return;

        Vector2 look = lookAction.ReadValue<Vector2>();
        yaw += look.x * lookSpeed * Time.deltaTime;
        pitch -= look.y * lookSpeed * Time.deltaTime;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        transform.rotation = Quaternion.Euler(pitch, yaw, 0f);
    }

    private void HandleMovement()
    {
        if (moveAction == null) return;

        Vector2 move = moveAction.ReadValue<Vector2>() * moveSpeed * Time.deltaTime;
        transform.Translate(move.x, move.y, 0f, Space.Self);
    }

    private void HandleAttack()
    {
        if (attackAction != null && attackAction.WasPressedThisFrame())
        {
            Rigidbody instance = Instantiate(bullet, transform.position, transform.rotation);
            Vector3 forward = transform.TransformDirection(Vector3.forward);
            instance.AddForce(forward * power);
            Destroy(instance.gameObject, 5f);
        }
    }

    private static float NormalizeAngle(float angle)
    {
        angle %= 360f;
        if (angle > 180f) angle -= 360f;
        return angle;
    }
}