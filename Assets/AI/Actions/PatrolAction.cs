using AI.Core;
using UnityEngine;

namespace AI.Actions
{
    /// <summary>
    /// Slow horizontal patrol that periodically flips direction.
    /// </summary>
    [CreateAssetMenu(fileName = "PatrolAction", menuName = "AI/Actions/Patrol")]
    public class PatrolAction : ActionBase
    {
        [Tooltip("Priority score used during selection.")]
        [SerializeField, Range(0f, 1f)] private float score = 0.2f;
        [Tooltip("Reset patrol direction whenever the action starts.")]
        [SerializeField] private bool resetDirectionOnEnter = false;

        public override BossActionId ActionId => BossActionId.Patrol;

        public override bool Precheck(Blackboard blackboard)
        {
            if (blackboard == null)
            {
                return false;
            }

            bool anySkillActive = blackboard.Get(BlackboardKeys.AnySkillActive, false);
            return !anySkillActive;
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
