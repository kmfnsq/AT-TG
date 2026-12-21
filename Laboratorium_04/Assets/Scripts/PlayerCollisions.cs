using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCollisions : MonoBehaviour
{
    [SerializeField] private Transform playerCamera;
    [SerializeField] private float reach = 3f;
    [SerializeField] private InputActionReference interactAction;

    void OnEnable() => interactAction.action.Enable();
    void OnDisable() => interactAction.action.Disable();

    void Update()
    {
        Debug.DrawRay(playerCamera.position, playerCamera.forward * reach, Color.red);

        if (Keyboard.current == null || !Keyboard.current.eKey.wasPressedThisFrame)
            return;

        if (Physics.Raycast(playerCamera.position, playerCamera.forward, out RaycastHit hit, reach,
                            ~0, QueryTriggerInteraction.Ignore))
        {
            var door = hit.collider.GetComponentInParent<DoorManager>();
            if (door == null)
                door = hit.collider.GetComponentInChildren<DoorManager>();

            if (door != null)
                door.DoorCheck();
        }
    }
}