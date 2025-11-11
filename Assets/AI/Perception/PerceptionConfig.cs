using UnityEngine;

namespace AI.Perception
{
    /// <summary>
    /// 描述 Boss 感知采样工作方式的 ScriptableObject。
    /// </summary>
    [CreateAssetMenu(fileName = "PerceptionConfig", menuName = "AI/Perception Config")]
    public class PerceptionConfig : ScriptableObject
    {
        [Tooltip("两次感知更新之间的秒数。")]
        [SerializeField, Min(0.01f)] private float updateInterval = 0.1f;
        [Tooltip("启用后，距离检测会忽略垂直偏移，仅使用水平绝对距离。")]
        [SerializeField] private bool useHorizontalDistance = true;
        [Tooltip("在未显式指定目标时用于自动获取玩家的层遮罩。")]
        [SerializeField] private LayerMask playerMask = -1;
        [Tooltip("用于可选自动获取玩家的半径，设为 0 可禁用。")]
        [SerializeField, Min(0f)] private float autoAcquireRadius = 30f;

        public float UpdateInterval => updateInterval;
        public bool UseHorizontalDistance => useHorizontalDistance;
        public LayerMask PlayerMask => playerMask;
        public float AutoAcquireRadius => autoAcquireRadius;
    }
}
