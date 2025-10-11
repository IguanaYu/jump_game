// 文件：Assets/_Project/Scripts/Data/ProjectileConfig.cs
using UnityEngine;

/// <summary>
/// 弹丸参数（命中与飞行特性）。
/// </summary>
[CreateAssetMenu(fileName = "ProjectileConfig", menuName = "Configs/Projectile")]
public class ProjectileConfig : ScriptableObject
{
    [Header("Lifetime & Damage")]
    [Tooltip("生存时长（秒）")]
    [Min(0.05f)] public float lifeSeconds = 3f;

    [Min(1)] public int baseDamage = 1;

    [Header("Physics")]
    [Tooltip("重力影响（2D 刚体），0 为完全无重力")]
    public float gravityScale = 0f;

    [Tooltip("用于 Overlap/可视化的命中半径（可选）")]
    [Min(0f)] public float radius = 0.1f;

    [Tooltip("能被命中的层（Enemy/Hero 等，不建议硬编码）")]
    public LayerMask collisionMask;

    [Header("VFX")]
    [Tooltip("命中时的特效（可为空）")]
    public GameObject hitVFX;

    [Header("Variance")]
    [Tooltip("初速随机扰动（±），用于轻微散布；0 为关闭")]
    [Min(0f)] public float speedVariance = 0f;
}
