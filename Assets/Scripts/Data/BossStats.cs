// 文件：Assets/_Project/Scripts/Data/BossStats.cs
using UnityEngine;

/// <summary>
/// Boss 的基础属性与阶段配置。
/// 攻击模式的具体顺序由 Boss 控制器根据 patterns 轮换或按阶段选择。
/// </summary>
[CreateAssetMenu(fileName = "BossStats", menuName = "Configs/Boss Stats")]
public class BossStats : ScriptableObject
{
    [Header("Identity")]
    public string displayName = "Tutorial Boss";

    [Header("Health")]
    [Min(1)] public int maxHealth = 50;

    [Header("Contact")]
    [Tooltip("与玩家实体接触时的伤害（如需要）")]
    [Min(0)] public int contactDamage = 1;

    [Header("Phases")]
    [Tooltip("阶段阈值（按生命比例降序，如 0.7、0.4）。MVP 可留空不启用。")]
    [Range(0f, 1f)] public float[] phaseThresholds;

    [Header("Patterns")]
    [Tooltip("攻击模式列表，控制器会按序轮换或基于阶段选择")]
    public AttackPattern[] patterns;
}
