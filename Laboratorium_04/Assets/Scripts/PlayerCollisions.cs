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

        if (!interactAction.action.WasPressedThisFrame())
            return;

        if (Physics.Raycast(playerCamera.position, playerCamera.forward, out RaycastHit hit, reach)
            && hit.collider.GetComponentInParent<DoorManager>() is DoorManager door)
            door.DoorCheck();
    }
}