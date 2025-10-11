// ???Assets/Scripts/Combat/DamageableHealth.cs
using System.Collections;
using System;
using UnityEngine;
using UnityEngine.Events;

[DisallowMultipleComponent]
public class DamageableHealth : MonoBehaviour, IDamageable
{
    [Header("Health Settings")]
    [SerializeField, Min(1)] private int maxHealth = 1;             // ???????
    [SerializeField] private bool fillHealthOnStart = true;          // ???????
    [SerializeField] private bool destroyOnDeath = true;             // ???????

    [Header("Hit Feedback")]
    [SerializeField] private SpriteRenderer spriteRenderer;          // ???????
    [SerializeField] private Color hitFlashColor = Color.white;      // ???????
    [SerializeField, Min(0f)] private float hitFlashDuration = 0.08f;// ???????

    [Header("Events")]
    [SerializeField] private UnityEvent onDamaged;                   // ???????
    [SerializeField] private UnityEvent onDeath;                     // ???????

    private int currentHealth;
    private Color originalColor = Color.white;
    private Coroutine flashRoutine;
    private Vector2 lastHitPoint;
    private bool hasDied;

    public event Action<int, int> HealthChanged;
    public event Action<int, int> Damaged;
    public event Action Died;

    public int MaxHealth => maxHealth;
    public int CurrentHealth => currentHealth;
    public bool IsDead => currentHealth <= 0;
    public float NormalizedHealth => maxHealth > 0 ? (float)currentHealth / maxHealth : 0f;
    public Vector2 LastHitPoint => lastHitPoint;

    private void Awake()
    {
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }

        maxHealth = Mathf.Max(1, maxHealth);
        if (fillHealthOnStart)
        {
            currentHealth = maxHealth;
        }
        else
        {
            currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        }

        hasDied = currentHealth <= 0;
    }

    private void OnEnable()
    {
        RaiseHealthChanged();
    }

    private void OnDisable()
    {
        RestoreSpriteColor();
    }

    public void ConfigureMaxHealth(int newMaxHealth, bool refillCurrent)
    {
        maxHealth = Mathf.Max(1, newMaxHealth);
        if (refillCurrent)
        {
            currentHealth = maxHealth;
        }
        else
        {
            currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        }

        hasDied = currentHealth <= 0;
        RaiseHealthChanged();
    }

    public void ApplyDamage(int amount, Vector2 hitPoint)
    {
        if (amount <= 0 || IsDead)
        {
            return;
        }

        int newValue = Mathf.Clamp(currentHealth - amount, 0, maxHealth);
        if (newValue == currentHealth)
        {
            return;
        }

        currentHealth = newValue;
        lastHitPoint = hitPoint;
        TriggerHitFeedback();
        Damaged?.Invoke(currentHealth, maxHealth);
        onDamaged?.Invoke();
        RaiseHealthChanged();

        if (currentHealth <= 0)
        {
            TriggerDeath();
        }
    }

    public void Heal(int amount)
    {
        if (amount <= 0 || IsDead)
        {
            return;
        }

        int newValue = Mathf.Clamp(currentHealth + amount, 0, maxHealth);
        if (newValue == currentHealth)
        {
            return;
        }

        currentHealth = newValue;
        hasDied = false;
        RaiseHealthChanged();
    }

    public void ForceSetHealth(int value)
    {
        int newValue = Mathf.Clamp(value, 0, maxHealth);
        if (newValue == currentHealth)
        {
            return;
        }

        currentHealth = newValue;
        hasDied = currentHealth <= 0 ? hasDied : false;
        RaiseHealthChanged();

        if (currentHealth <= 0)
        {
            TriggerDeath();
        }
    }

    public void RestoreFullHealth()
    {
        if (currentHealth == maxHealth)
        {
            return;
        }

        currentHealth = maxHealth;
        hasDied = false;
        RaiseHealthChanged();
    }

    private void RaiseHealthChanged()
    {
        HealthChanged?.Invoke(currentHealth, maxHealth);
    }

    private void TriggerHitFeedback()
    {
        if (flashRoutine != null)
        {
            StopCoroutine(flashRoutine);
        }

        if (spriteRenderer == null || hitFlashDuration <= 0f)
        {
            return;
        }

        flashRoutine = StartCoroutine(FlashSpriteRoutine());
    }

    private IEnumerator FlashSpriteRoutine()
    {
        spriteRenderer.color = hitFlashColor;
        yield return new WaitForSeconds(hitFlashDuration);
        RestoreSpriteColor();
        flashRoutine = null;
    }

    private void RestoreSpriteColor()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.color = originalColor;
        }

        if (flashRoutine != null)
        {
            StopCoroutine(flashRoutine);
            flashRoutine = null;
        }
    }

    private void TriggerDeath()
    {
        if (hasDied)
        {
            return;
        }

        hasDied = true;
        Died?.Invoke();
        onDeath?.Invoke();

        if (destroyOnDeath)
        {
            Destroy(gameObject);
        }
    }
}
