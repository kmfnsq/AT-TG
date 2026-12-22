using UnityEngine;

// Opens the door when the player enters the area in front of it,
// but only once the player has collected enough power cells.
public class TriggerZone : MonoBehaviour
{
    [SerializeField] private int cellsRequired = 4;
    
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")
        && other.TryGetComponent(out Inventory inventory)
        && inventory.Charge >= cellsRequired)
            transform.Find("door").GetComponent<DoorManager>().DoorCheck();
    }
}