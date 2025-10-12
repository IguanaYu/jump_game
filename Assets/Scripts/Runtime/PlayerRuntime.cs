// ???Assets/Scripts/Runtime/PlayerRuntime.cs
using System;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(DamageableHealth))]
public class PlayerRuntime : MonoBehaviour
{
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private DamageableHealth damageableHealth;
    [SerializeField] private GameFlowLiteController flowController;

    public event Action<int> HealthChanged;

    public PlayerStats PlayerStats => playerStats;
    public int CurrentHealth => damageableHealth != null ? damageableHealth.CurrentHealth : 0;
    public bool IsDead => damageableHealth != null && damageableHealth.IsDead;

    private void Reset()
    {
        damageableHealth = GetComponent<DamageableHealth>();
        if (flowController == null)
        {
            flowController = FindObjectOfType<GameFlowLiteController>();
        }
    }

    private void Awake()
    {
        if (damageableHealth == null)
        {
            damageableHealth = GetComponent<DamageableHealth>();
        }

        if (flowController == null)
        {
            flowController = FindObjectOfType<GameFlowLiteController>();
        }

        if (playerStats != null && damageableHealth != null)
        {
            damageableHealth.ConfigureMaxHealth(playerStats.maxHealth, true);
        }
    }

    private void OnEnable()
    {
        if (damageableHealth == null)
        {
            return;
        }

        damageableHealth.HealthChanged += HandleHealthChanged;
        damageableHealth.Died += HandleDeath;
        HandleHealthChanged(damageableHealth.CurrentHealth, damageableHealth.MaxHealth);
    }

    private void OnDisable()
    {
        if (damageableHealth == null)
        {
            return;
        }

        damageableHealth.HealthChanged -= HandleHealthChanged;
        damageableHealth.Died -= HandleDeath;
    }

    public void ApplyDamage(int amount, Vector2 hitPoint)
    {
        damageableHealth?.ApplyDamage(amount, hitPoint);
    }

    public void ApplyDamage(int amount)
    {
        damageableHealth?.ApplyDamage(amount, transform.position);
    }

    public void Heal(int amount)
    {
        damageableHealth?.Heal(amount);
    }

    public void RestoreFullHealth()
    {
        damageableHealth?.RestoreFullHealth();
    }

    public void ForceSetHealth(int newHealth)
    {
        damageableHealth?.ForceSetHealth(newHealth);
    }

    private void HandleHealthChanged(int current, int maximum)
    {
        HealthChanged?.Invoke(current);
    }

    private void HandleDeath()
    {
        flowController?.EndWithLose();
    }
}
