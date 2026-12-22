using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Inventory : MonoBehaviour
{
    [SerializeField] private AudioClip collectSound;

    [Header("Charge indicators")]
    [SerializeField] private RawImage chargeHud;
    [SerializeField] private Image chargeFill;
    [SerializeField] private TMP_Text chargeText;
    [SerializeField] private int maxCharge = 4;

    [Header("Generator")]
    [SerializeField] private Texture2D[] meterCharge;
    [SerializeField] private Renderer meter;

    private int charge;
    public int Charge => charge;
    void Awake() => Refresh();

    public void CellPickup()
    {
        AudioSource.PlayClipAtPoint(collectSound, transform.position);
        charge++;
        Refresh();
        HudOn();

        int level = Mathf.Min(charge, meterCharge.Length - 1);
        meter.material.mainTexture = meterCharge[level];
    }

    public void HudOn() => SetHud(true);
    public void HudOff() => SetHud(false);

    private void SetHud(bool visible)
    {
        chargeHud.enabled = visible;
        chargeFill.enabled = visible;
        chargeText.enabled = visible;
    }

    private void Refresh()
    {
        int shown = Mathf.Min(charge, maxCharge);
        chargeFill.fillAmount = (float)shown / maxCharge;
        chargeText.text = $"{shown} / {maxCharge}";
    }
}