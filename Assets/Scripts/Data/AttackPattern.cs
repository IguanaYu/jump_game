// 文件：Assets/_Project/Scripts/Data/AttackPattern.cs
using UnityEngine;

/// <summary>
/// Boss 的单个攻击模式（前摇→出招→后摇→冷却），
/// 内部通过一个指定的 WeaponConfig 发射弹幕。
/// </summary>
[CreateAssetMenu(fileName = "AttackPattern", menuName = "Configs/Boss Attack Pattern")]
public class AttackPattern : ScriptableObject
{
    public enum AimType
    {
        Forward,   // 按朝向
        AtPlayer,  // 朝向玩家
        Sweep      // 横扫（MVP 可暂不实现）
    }

    [Header("Meta")]
    public string patternName = "Straight Shot";

    [Header("Timings")]
    [Tooltip("前摇时长（读招提示）")]
    [Min(0f)] public float windup = 0.4f;
    [Tooltip("出招时长")]
    [Min(0f)] public float active = 0.6f;
    [Tooltip("后摇时长")]
    [Min(0f)] public float recovery = 0.5f;
    [Tooltip("与下一个模式之间的冷却")]
    [Min(0f)] public float cooldown = 0.5f;

    [Header("Weapon")]
    [Tooltip("该模式使用的武器配置")]
    public WeaponConfig weapon;

    [Header("Behavior")]
    public AimType aimType = AimType.Forward;

    [Tooltip("连发轮次数（同一模式连续执行次数）")]
    [Min(1)] public int loop = 1;
}
