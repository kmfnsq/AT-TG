using UnityEngine;

public class TriggerZone : MonoBehaviour
{
    DoorManager door;

    void Awake()
    {
        door = transform.Find("door").GetComponent<DoorManager>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            door.PlayerEntered();
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
            door.PlayerExited();
    }
}