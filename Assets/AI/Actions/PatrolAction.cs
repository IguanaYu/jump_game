using AI.Core;
using UnityEngine;

namespace AI.Actions
{
    /// <summary>
    /// 缓慢的水平巡逻，会周期性地翻转方向。
    /// </summary>
    [CreateAssetMenu(fileName = "PatrolAction", menuName = "AI/Actions/Patrol")]
    public class PatrolAction : ActionBase
    {
        [Tooltip("用于选择时的优先级分数。")]
        [SerializeField, Range(0f, 1f)] private float score = 0.2f;
        [Tooltip("动作开始时是否重置巡逻方向。")]
        [SerializeField] private bool resetDirectionOnEnter = false;

        public override BossActionId ActionId => BossActionId.Patrol;

        public override bool Precheck(Blackboard blackboard)
        {
            return true;
        }

        public override float Score(Blackboard blackboard)
        {
            return score;
        }

        public override void OnEnter(BossAIController controller, Blackboard blackboard)
        {
            if (resetDirectionOnEnter)
            {
                controller.ResetPatrolDirection();
            }
        }

        public override void Execute(BossAIController controller, Blackboard blackboard, float deltaTime)
        {
            if (controller == null)
            {
                return;
            }

            controller.TickPatrol(deltaTime);
        }
    }
}
