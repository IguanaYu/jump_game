// 文件：Assets/_Project/Scripts/Data/PlayerStats.cs
using UnityEngine;

/// <summary>
/// 玩家可调参数（只读配置）。
/// 运行时生命等易变数据请放在 Runtime/组件里。
/// </summary>
[CreateAssetMenu(fileName = "PlayerStats", menuName = "Configs/Player Stats")]
public class PlayerStats : ScriptableObject
{
    [Header("Health")]
    [Min(1)]
    public int maxHealth = 3;

    [Header("Movement")]
    [Min(0f)] public float moveMaxSpeed = 5f;
    [Min(0f)] public float moveAcceleration = 10f;
    [Min(0f)] public float damping = 8f;

    [Header("Jump")]
    [Min(0f)] public float jumpForce = 8f;
    [Tooltip("容错起跳时间窗（如 0.08），0 表示关闭")]
    [Min(0f)] public float coyoteTime = 0f;

    [Header("Environment")]
    [Tooltip("落地检测层（只勾 Ground）")]
    public LayerMask groundMask;

    [Header("Default Weapon")]
    [Tooltip("初始武器，可为空（无武器）")]
    public WeaponConfig defaultWeapon;
}
