using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HealthUI : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] private HealthSO healthSO;

    [Header("UI Elements")]
    [Tooltip("UI Image set to Image Type = Filled (Horizontal).")]
    [SerializeField] private Image healthBarFill;

    [Tooltip("Optional TextMeshProUGUI on this object or assigned here.")]
    [SerializeField] private TextMeshProUGUI healthText;

    [Header("Bar Animation")]
    [SerializeField] private float smoothSpeed = 12f;

    private float targetFill = 1f;

    private void Awake()
    {
        if (healthText == null)
        {
            healthText = GetComponent<TextMeshProUGUI>();
        }
    }

    private void OnEnable()
    {
        if (healthSO != null)
        {
            healthSO.OnHealthChanged += HandleHealthChanged;
            HandleHealthChanged(healthSO.CurrentHealth, healthSO.MaxHealth);
        }
    }

    private void OnDisable()
    {
        if (healthSO != null)
        {
            healthSO.OnHealthChanged -= HandleHealthChanged;
        }
    }

    private void Update()
    {
        if (healthBarFill != null)
        {
            healthBarFill.fillAmount = Mathf.Lerp(
                healthBarFill.fillAmount,
                targetFill,
                smoothSpeed * Time.deltaTime
            );
        }
    }

    private void HandleHealthChanged(float current, float max)
    {
        targetFill = max > 0f ? Mathf.Clamp01(current / max) : 0f;

        if (healthBarFill != null && Mathf.Approximately(targetFill, 1f))
        {
            healthBarFill.fillAmount = 1f;
        }

        if (healthText != null)
        {
            healthText.text = $"Health: {Mathf.CeilToInt(current)}";
        }
    }
}