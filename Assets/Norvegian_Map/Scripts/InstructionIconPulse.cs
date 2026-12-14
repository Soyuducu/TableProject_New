using UnityEngine;
using UnityEngine.UI;

public class InstructionIconPulse : MonoBehaviour
{
    [SerializeField] private Image icon;

    [Header("Pulse")]
    [Range(0f, 1f)]
    [SerializeField] private float minAlpha = 0.65f;

    [Range(0f, 1f)]
    [SerializeField] private float maxAlpha = 1f;

    [SerializeField] private float pulseDuration = 2f;

    private Color baseColor;

    private void Awake()
    {
        if (icon == null)
            icon = GetComponent<Image>();

        if (icon != null)
            baseColor = icon.color;
    }

    private void Update()
    {
        if (icon == null)
            return;

        float t = Mathf.PingPong(
            Time.time / pulseDuration,
            1f
        );

        t = Mathf.SmoothStep(0f, 1f, t);

        float alpha = Mathf.Lerp(
            minAlpha,
            maxAlpha,
            t
        );

        Color color = baseColor;
        color.a = alpha;

        icon.color = color;
    }
}