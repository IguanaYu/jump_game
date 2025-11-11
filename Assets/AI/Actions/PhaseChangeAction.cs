using AI.Core;
using UnityEngine;

namespace AI.Actions
{
    /// <summary>
    /// 预留给未来 Boss 阶段切换逻辑的占位符。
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
            // 有意留空，留待未来扩展。
        }
    }
}
