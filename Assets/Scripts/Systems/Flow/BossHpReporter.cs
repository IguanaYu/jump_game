using System;
using UnityEngine;

/// <summary>
/// Reports boss HP threshold crossings through the flow event bus.
/// </summary>
[DisallowMultipleComponent]
public class BossHpReporter : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private FlowLiteConfig config;
    [SerializeField] private GameFlowLiteController flowController;
    [SerializeField] private DamageableHealth bossHealth;

    [Header("Behaviour")]
    [SerializeField] private bool autoDetectBossHealth = true;

    private bool[] thresholdReady = Array.Empty<bool>();
    private bool isActive;

    private FlowLiteConfig ActiveConfig => config != null ? config : flowController != null ? flowController.Config : null;

    private void Awake()
    {
        if (bossHealth == null && autoDetectBossHealth)
        {
            bossHealth = GetComponent<DamageableHealth>();
        }

        if (flowController == null)
        {
            flowController = FindObjectOfType<GameFlowLiteController>();
        }
    }

    private void OnEnable()
    {
        EventBus.GameStart += HandleGameStart;
        EventBus.GameWin += HandleGameEnd;
        EventBus.GameLose += HandleGameEnd;

        if (bossHealth != null)
        {
            bossHealth.HealthChanged += HandleHealthChanged;
            bossHealth.Died += HandleBossDeath;
        }

        PrepareThresholdState();

        if (flowController != null && flowController.State == GameFlowLiteController.FlowState.Fight)
        {
            HandleGameStart();
        }
    }

    private void OnDisable()
    {
        EventBus.GameStart -= HandleGameStart;
        EventBus.GameWin -= HandleGameEnd;
        EventBus.GameLose -= HandleGameEnd;

        if (bossHealth != null)
        {
            bossHealth.HealthChanged -= HandleHealthChanged;
            bossHealth.Died -= HandleBossDeath;
        }
    }

    /// <summary>
    /// Manual hook for feeding HP ratio (0-1) if the reporter is not listening to DamageableHealth.
    /// </summary>
    public void UpdateHpRatio(float ratio)
    {
        ProcessHpRatio(Mathf.Clamp01(ratio));
    }

    private void HandleGameStart()
    {
        isActive = true;
        PrepareThresholdState();

        if (bossHealth != null)
        {
            ProcessHpRatio(bossHealth.NormalizedHealth);
        }
    }

    private void HandleGameEnd()
    {
        isActive = false;
    }

    private void HandleHealthChanged(int current, int maximum)
    {
        if (maximum <= 0)
        {
            ProcessHpRatio(0f);
            return;
        }

        ProcessHpRatio(Mathf.Clamp01((float)current / maximum));
    }

    private void HandleBossDeath()
    {
        ProcessHpRatio(0f);
        flowController?.EndWithWin();
    }

    private void PrepareThresholdState()
    {
        FlowLiteConfig activeConfig = ActiveConfig;
        int count = activeConfig != null && activeConfig.hpThresholds != null
            ? activeConfig.hpThresholds.Length
            : 0;

        if (count <= 0)
        {
            thresholdReady = Array.Empty<bool>();
            return;
        }

        if (thresholdReady == null || thresholdReady.Length != count)
        {
            thresholdReady = new bool[count];
        }

        float currentRatio = bossHealth != null && bossHealth.MaxHealth > 0
            ? Mathf.Clamp01((float)bossHealth.CurrentHealth / bossHealth.MaxHealth)
            : 1f;

        for (int i = 0; i < count; i++)
        {
            thresholdReady[i] = currentRatio > Mathf.Clamp01(activeConfig.hpThresholds[i]);
        }
    }

    private void ProcessHpRatio(float ratio)
    {
        if (!isActive)
        {
            return;
        }

        FlowLiteConfig activeConfig = ActiveConfig;
        if (activeConfig == null || !activeConfig.enableHpTriggers || activeConfig.hpThresholds == null)
        {
            return;
        }

        if (thresholdReady == null || thresholdReady.Length != activeConfig.hpThresholds.Length)
        {
            thresholdReady = new bool[activeConfig.hpThresholds.Length];
            for (int i = 0; i < thresholdReady.Length; i++)
            {
                thresholdReady[i] = true;
            }
        }

        for (int i = 0; i < activeConfig.hpThresholds.Length; i++)
        {
            float threshold = Mathf.Clamp01(activeConfig.hpThresholds[i]);

            if (thresholdReady[i] && ratio <= threshold)
            {
                EventBus.RaiseBossHpBelow(threshold);

                if (activeConfig.fireOnce)
                {
                    thresholdReady[i] = false;
                }
                else
                {
                    thresholdReady[i] = false;
                }
            }
            else if (!activeConfig.fireOnce && ratio > threshold)
            {
                thresholdReady[i] = true;
            }
        }
    }
}
