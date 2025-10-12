using System;

/// <summary>
/// Lightweight event hub for the flow system to decouple trigger sources from listeners.
/// </summary>
public static class EventBus
{
    public static event Action GameStart;
    public static event Action GameWin;
    public static event Action GameLose;
    public static event Action<int> TimeReached;
    public static event Action<float> BossHpBelow;

    public static void RaiseGameStart()
    {
        GameStart?.Invoke();
    }

    public static void RaiseGameWin()
    {
        GameWin?.Invoke();
    }

    public static void RaiseGameLose()
    {
        GameLose?.Invoke();
    }

    public static void RaiseTimeReached(int seconds)
    {
        TimeReached?.Invoke(seconds);
    }

    public static void RaiseBossHpBelow(float ratio)
    {
        BossHpBelow?.Invoke(ratio);
    }
}
