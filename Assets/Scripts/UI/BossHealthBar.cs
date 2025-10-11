// ???Assets/Scripts/UI/BossHealthBar.cs
using UnityEngine;


[DefaultExecutionOrder(100)]
public class BossHealthBar : MonoBehaviour
{
    [SerializeField] private DamageableHealth bossHealth; // ???????
    [SerializeField] private Transform fillTransform;     // ???????

    [SerializeField] private Vector3 initialScale = Vector3.one;



    private void Awake()
    {
        CacheInitialScale();
    }

    private void OnEnable()
    {
        CacheInitialScale();
        ApplyBoss(bossHealth);
        // if (bossHealth != null)
        // {
        //     bossHealth.HealthChanged += HandleHealthChanged;
        // }
    }

    private void OnDisable()
    {
        if (bossHealth != null)
        {
            bossHealth.HealthChanged -= HandleHealthChanged;
        }
    }

    public void SetBoss(DamageableHealth newBoss)
    {
        if (bossHealth == newBoss)
        {
            if (newBoss != null)
            {
                HandleHealthChanged(newBoss.CurrentHealth, newBoss.MaxHealth); // ???? ScriptableObject?
                bossHealth.HealthChanged += HandleHealthChanged;
            }
            
            return;
        }

        if (bossHealth != null)
        {
            bossHealth.HealthChanged -= HandleHealthChanged;
        }

        bossHealth = newBoss;

        if (bossHealth != null)
        {
            bossHealth.HealthChanged += HandleHealthChanged;
            HandleHealthChanged(bossHealth.CurrentHealth, bossHealth.MaxHealth);
        }
        else
        {
            UpdateFillAmount(0f);
        }
    }

    private void CacheInitialScale()
    {
        if (fillTransform != null)
        {
            initialScale = fillTransform.localScale;
        }
    }

    private void ApplyBoss(DamageableHealth newBoss)
    {
        SetBoss(newBoss);
    }

    private void HandleHealthChanged(int current, int maximum)
    {
        Debug.Log("current: " + current + ", maximum: " + maximum);
        if (maximum <= 0)
        {
            UpdateFillAmount(0f);
            return;
        }

        float ratio = Mathf.Clamp01((float)current / maximum);
        Debug.Log("ratio: " + ratio);
        UpdateFillAmount(ratio);
    }

    private void UpdateFillAmount(float normalized)
    {
        if (fillTransform == null)
        {
            return;
        }

        Vector3 scale = initialScale;
        scale.x = initialScale.x * normalized;
        fillTransform.localScale = scale;
    }

// #if UNITY_EDITOR
//     private void OnValidate()
//     {
//         if (!Application.isPlaying)
//         {
//             CacheInitialScale();
//             if (bossHealth != null)
//             {
//                 HandleHealthChanged(bossHealth.CurrentHealth, bossHealth.MaxHealth);
//             }
//             else
//             {
//                 UpdateFillAmount(1f);
//             }
//         }
//     }
// #endif
}
