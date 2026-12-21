using UnityEngine;
// A power cell that spins in place and is picked up when the player walks into it.

public class PowerCell : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 100f;
    
    void Update()
    {
        transform.Rotate(0f, rotationSpeed * Time.deltaTime, 0f, Space.World);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out Inventory inventory))
        {
            inventory.CellPickup();
            Destroy(gameObject);
        }
    }
}