using UnityEngine;

// What the player carries: for now, the number of power cells.
public class Inventory : MonoBehaviour
{
    [SerializeField] private AudioClip collectSound;
    private int charge;
    public int Charge => charge;

    public void CellPickup()
    {
        AudioSource.PlayClipAtPoint(collectSound, transform.position);
        charge++;
        Debug.Log($"Zebrane ogniwa: {charge}");
    }
}