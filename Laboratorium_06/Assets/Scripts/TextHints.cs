using TMPro;
using UnityEngine;

[RequireComponent(typeof(TextMeshProUGUI))]
public class TextHints : MonoBehaviour
{
    [SerializeField] private float displayTime = 4f;
    [SerializeField] private float fadeTime = 1f;

    private TextMeshProUGUI hintText;
    private float timer;

    void Awake()
    {
        hintText = GetComponent<TextMeshProUGUI>();
        hintText.enabled = false;
    }

    void Update()
    {
        if (!hintText.enabled)
            return;

        timer += Time.deltaTime;
        hintText.alpha = Mathf.Clamp01((displayTime - timer) / fadeTime);

        if (timer >= displayTime)
            hintText.enabled = false;
    }

    public void ShowHint(string message)
    {
        hintText.text = message;
        hintText.alpha = 1f;   // reset after the previous fade
        hintText.enabled = true;
        timer = 0f;
    }
}