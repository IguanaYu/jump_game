// 文件：Assets/_Project/Scripts/Data/WeaponConfig.cs
using UnityEngine;

/// <summary>
/// 武器开火参数（玩家/敌人通用）。
/// </summary>
[CreateAssetMenu(fileName = "WeaponConfig", menuName = "Configs/Weapon")]
public class WeaponConfig : ScriptableObject
{
    [Header("Fire Control")]
    [Tooltip("每秒发射次数上限")]
    [Min(0.1f)] public float fireRate = 6f;

    [Min(1)] public int burstCount = 1;
    [Tooltip("单次齐射的扩散角度（度）")]
    [Min(0f)] public float spreadAngle = 0f;

    [Header("Ballistics")]
    [Tooltip("弹丸初速")]
    [Min(0f)] public float muzzleSpeed = 12f;

    [Header("Projectile")]
    [Tooltip("使用的弹丸配置")]
    public ProjectileConfig projectile;

    [Header("Muzzle Offsets")]
    [Tooltip("相对武器挂点的发射点偏移（世界或局部，由武器实现决定）")]
    public Vector2[] muzzleOffsets;
}
