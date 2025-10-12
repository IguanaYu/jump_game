using System;
using UnityEngine;

/// <summary>
/// Minimal fight flow controller that tracks global state and fires configured milestones.
/// </summary>
public class GameFlowLiteController : MonoBehaviour
{
    public enum FlowState
    {
        Idle,
        Fight,
        End
    }

    [Header("Configuration")]
    [SerializeField] private FlowLiteConfig config;
    [SerializeField] private bool autoStartOnEnable = true;

    private FlowState state = FlowState.Idle;
    private float elapsed;
    private float previousElapsed;
    private bool[] timeMilestoneFired = Array.Empty<bool>();

    public FlowLiteConfig Config => config;
    public FlowState State => state;
    public float Elapsed => elapsed;

    private void Awake()
    {
        ResetTimeMilestones();
    }

    private void OnEnable()
    {
        if (state == FlowState.Fight)
        {
            ResetTimeMilestones();
        }
    }

    private void Start()
    {
        if (autoStartOnEnable && state == FlowState.Idle)
        {
            StartFight();
        }
    }

    private void Update()
    {
        if (state != FlowState.Fight)
        {
            return;
        }

        float delta = Time.deltaTime * Time.timeScale;
        previousElapsed = elapsed;
        elapsed += delta;
        ProcessTimeTriggers(previousElapsed, elapsed);
    }

    public void StartFight()
    {
        state = FlowState.Fight;
        elapsed = 0f;
        previousElapsed = 0f;
        ResetTimeMilestones();
        EventBus.RaiseGameStart();
    }

    public void EndWithWin()
    {
        if (state == FlowState.End)
        {
            return;
        }

        state = FlowState.End;
        EventBus.RaiseGameWin();
    }

    public void EndWithLose()
    {
        if (state == FlowState.End)
        {
            return;
        }

        state = FlowState.End;
        EventBus.RaiseGameLose();
    }

    public void ResetRun()
    {
        state = FlowState.Idle;
        elapsed = 0f;
        previousElapsed = 0f;
        ResetTimeMilestones();
    }

    private void ResetTimeMilestones()
    {
        int count = config != null && config.timeMilestonesSeconds != null
            ? config.timeMilestonesSeconds.Length
            : 0;

        if (count <= 0)
        {
            timeMilestoneFired = Array.Empty<bool>();
            return;
        }

        if (timeMilestoneFired == null || timeMilestoneFired.Length != count)
        {
            timeMilestoneFired = new bool[count];
        }
        else
        {
            Array.Clear(timeMilestoneFired, 0, timeMilestoneFired.Length);
        }
    }

    private void ProcessTimeTriggers(float previousTime, float currentTime)
    {
        if (config == null || !config.enableTimeTriggers || config.timeMilestonesSeconds == null)
        {
            return;
        }

        if (timeMilestoneFired == null || timeMilestoneFired.Length != config.timeMilestonesSeconds.Length)
        {
            timeMilestoneFired = new bool[config.timeMilestonesSeconds.Length];
        }

        for (int i = 0; i < config.timeMilestonesSeconds.Length; i++)
        {
            int milestone = Mathf.Max(0, config.timeMilestonesSeconds[i]);

            if (config.fireOnce && timeMilestoneFired[i])
            {
                continue;
            }

            bool crossed = previousTime < milestone && currentTime >= milestone;
            if (!crossed)
            {
                continue;
            }

            EventBus.RaiseTimeReached(milestone);

            if (config.fireOnce)
            {
                timeMilestoneFired[i] = true;
            }
        }
    }
}
