using UnityEngine;
using UnityEngine.UI;

// What the player carries: for now, the number of power cells.
// Also shows the charge on the screen and on the generator.
public class Inventory : MonoBehaviour
{
    [SerializeField] private AudioClip collectSound;
    [Header("Charge indicators")]
    [SerializeField] private Texture2D[] hudCharge;
    [SerializeField] private RawImage chargeHud;
    [SerializeField] private Texture2D[] meterCharge;
    [SerializeField] private Renderer meter;

    private int charge;
    public int Charge => charge;

    public void CellPickup()
    {
        AudioSource.PlayClipAtPoint(collectSound, transform.position);
        charge++;
        Debug.Log($"Zebrane ogniwa: {charge}");
        HudOn();
        int level = Mathf.Min(charge, hudCharge.Length - 1);
        chargeHud.texture = hudCharge[level];
        meter.material.mainTexture = meterCharge[level];
    }
    
    public void HudOn() => chargeHud.enabled = true;
    public void HudOff() => chargeHud.enabled = false;
}