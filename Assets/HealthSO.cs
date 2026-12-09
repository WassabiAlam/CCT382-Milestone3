using System;
using UnityEngine;

[CreateAssetMenu(fileName = "HealthSO", menuName = "ScriptableObjects/HealthSO")]
public class HealthSO : ScriptableObject
{
    [Header("Health Settings")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float currentHealth;

    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;

    /// <summary>
    /// Invoked whenever health changes. Parameters: (currentHealth, maxHealth).
    /// </summary>
    public event Action<float, float> OnHealthChanged;

    private void OnEnable()
    {
        ResetHealth();
    }

    public void Subtract(float amount)
    {
        if (amount <= 0f) return;

        currentHealth = Mathf.Max(currentHealth - amount, 0f);
        Debug.Log($"Health reduced by {amount}. Current Health: {currentHealth}");
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    public void ResetHealth()
    {
        currentHealth = maxHealth;
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }
}