using UnityEngine;

/// <summary>
/// Sample subscriber that prints all flow events for verification.
/// </summary>
public class FlowLiteLogger : MonoBehaviour
{
    private void OnEnable()
    {
        EventBus.GameStart += HandleGameStart;
        EventBus.GameWin += HandleGameWin;
        EventBus.GameLose += HandleGameLose;
        EventBus.TimeReached += HandleTimeReached;
        EventBus.BossHpBelow += HandleBossHpBelow;
    }

    private void OnDisable()
    {
        EventBus.GameStart -= HandleGameStart;
        EventBus.GameWin -= HandleGameWin;
        EventBus.GameLose -= HandleGameLose;
        EventBus.TimeReached -= HandleTimeReached;
        EventBus.BossHpBelow -= HandleBossHpBelow;
    }

    private void HandleGameStart()
    {
        Debug.Log("[FlowLite] GameStart");
    }

    private void HandleGameWin()
    {
        Debug.Log("[FlowLite] GameWin");
    }

    private void HandleGameLose()
    {
        Debug.Log("[FlowLite] GameLose");
    }

    private void HandleTimeReached(int seconds)
    {
        Debug.Log($"[FlowLite] TimeReached: {seconds}s");
    }

    private void HandleBossHpBelow(float ratio)
    {
        Debug.Log($"[FlowLite] BossHpBelow: {ratio:0.00}");
    }
}
