// 文件：Assets/_Project/Scripts/UI/HudController.cs
using UnityEngine;
using UnityEngine.UI;

public class HudController : MonoBehaviour
{
    [SerializeField] private PlayerRuntime playerRuntime;
    [SerializeField] private Text healthLabel;

    private PlayerRuntime activeRuntime;

    private void OnEnable()
    {
        ApplyRuntime(playerRuntime);
    }

    private void LateUpdate()
    {
        if (activeRuntime != playerRuntime)
        {
            ApplyRuntime(playerRuntime);
        }
    }

    private void OnDisable()
    {
        if (activeRuntime != null)
        {
            activeRuntime.HealthChanged -= HandleHealthChanged;
            activeRuntime = null;
        }
    }

    private void ApplyRuntime(PlayerRuntime runtime)
    {
        if (activeRuntime == runtime)
        {
            if (activeRuntime != null)
            {
                HandleHealthChanged(activeRuntime.CurrentHealth);
            }
            else
            {
                UpdateLabel(0);
            }

            return;
        }

        if (activeRuntime != null)
        {
            activeRuntime.HealthChanged -= HandleHealthChanged;
        }

        activeRuntime = runtime;

        if (activeRuntime != null)
        {
            activeRuntime.HealthChanged += HandleHealthChanged;
            HandleHealthChanged(activeRuntime.CurrentHealth);
        }
        else
        {
            UpdateLabel(0);
        }
    }

    private void HandleHealthChanged(int value)
    {
        UpdateLabel(value);
    }

    private void UpdateLabel(int value)
    {
        if (healthLabel == null)
        {
            return;
        }

        healthLabel.text = $"HP: {value}";
    }
}
