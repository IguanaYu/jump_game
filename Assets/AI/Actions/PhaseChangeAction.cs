using AI.Core;
using UnityEngine;

namespace AI.Actions
{
    /// <summary>
    /// Placeholder for future boss phase change logic.
    /// </summary>
    [CreateAssetMenu(fileName = "PhaseChangeAction", menuName = "AI/Actions/Phase Change")]
    public class PhaseChangeAction : ActionBase
    {
        public override BossActionId ActionId => BossActionId.PhaseChange;

        public override bool Precheck(Blackboard blackboard)
        {
            return false;
        }

        public override float Score(Blackboard blackboard)
        {
            return 0f;
        }

        public override void Execute(BossAIController controller, Blackboard blackboard, float deltaTime)
        {
            // Intentionally left blank for future extension.
        }
    }
}
