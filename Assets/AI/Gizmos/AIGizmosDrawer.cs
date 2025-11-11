using AI.Core;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace AI.Debugging
{
    /// <summary>
    /// 绘制用于可视化射击范围与当前动作状态的辅助图。
    /// </summary>
    [ExecuteAlways]
    [DisallowMultipleComponent]
    public class AIGizmosDrawer : MonoBehaviour
    {
        [Tooltip("绘制辅助图时采样的 AI 控制器，默认为当前物体上的组件。")]
        [SerializeField] private BossAIController controller;
        [Tooltip("绘制射击范围时使用的线框颜色。")]
        [SerializeField] private Color shootRangeColor = new Color(1f, 0.25f, 0f, 0.7f);
        [Tooltip("调试标签的高度偏移。")]
        [SerializeField] private float labelHeight = 1.5f;

        private void OnDrawGizmosSelected()
        {
            BossAIController targetController = controller != null ? controller : GetComponent<BossAIController>();
            if (targetController == null)
            {
                return;
            }

            float range = targetController.GetShootRange();
            if (range > 0f)
            {
                UnityEngine.Gizmos.color = shootRangeColor;
                UnityEngine.Gizmos.DrawWireSphere(targetController.transform.position, range);
            }

#if UNITY_EDITOR
            Blackboard blackboard = targetController.Blackboard;
            string actionName = targetController.CurrentActionId.ToString();
            float distance = blackboard != null ? blackboard.Get(BlackboardKeys.DistToPlayer, 0f) : 0f;
            Handles.color = Color.white;
            Handles.Label(targetController.transform.position + Vector3.up * labelHeight,
                $"动作: {actionName}\n距离: {distance:0.0}");
#endif
        }
    }
}
