using AI.Core;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace AI.Debugging
{
    /// <summary>
    /// Draws gizmos for visualising shoot range and current action state.
    /// </summary>
    [ExecuteAlways]
    [DisallowMultipleComponent]
    public class AIGizmosDrawer : MonoBehaviour
    {
        [Tooltip("AI controller to sample when drawing gizmos. Defaults to the component on this GameObject.")]
        [SerializeField] private BossAIController controller;
        [Tooltip("Wire colour used for shoot range.")]
        [SerializeField] private Color shootRangeColor = new Color(1f, 0.25f, 0f, 0.7f);
        [Tooltip("Height offset for debug labels.")]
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
                $"Action: {actionName}\nDist: {distance:0.0}");
#endif
        }
    }
}
