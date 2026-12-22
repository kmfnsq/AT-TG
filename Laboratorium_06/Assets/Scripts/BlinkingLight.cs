using UnityEngine;

[RequireComponent(typeof(Light))]
public class BlinkingLight : MonoBehaviour
{
    [SerializeField] private Inventory inventory;
    [SerializeField] private int cellsRequired = 4;
    [SerializeField] private float interval = 0.5f;

    private Light doorLight;
    private float timer;

    void Awake() => doorLight = GetComponent<Light>();

    void Update()
    {
        if (inventory.Charge >= cellsRequired)
        {
            doorLight.enabled = true;   // stay on
            enabled = false;            // stop this script
            return;
        }

        timer += Time.deltaTime;
        if (timer >= interval)
        {
            doorLight.enabled = !doorLight.enabled;
            timer = 0f;
        }
    }
}