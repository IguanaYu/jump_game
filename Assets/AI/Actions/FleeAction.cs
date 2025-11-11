using AI.Core;
using UnityEngine;

namespace AI.Actions
{
    /// <summary>
    /// 当血量低于设定阈值时远离玩家。
    /// </summary>
    [CreateAssetMenu(fileName = "FleeAction", menuName = "AI/Actions/Flee")]
    public class FleeAction : ActionBase
    {
        private const float DefaultScore = 1f;

        [Tooltip("触发逃离行为的血量比例阈值。")]
        [SerializeField, Range(0f, 1f)] private float hpThreshold = 0.3f;

        public override BossActionId ActionId => BossActionId.Flee;

        public override bool Precheck(Blackboard blackboard)
        {
            float hpPercent = blackboard.Get(BlackboardKeys.HpPercent, 1f);
            return hpPercent <= hpThreshold;
        }

        public override float Score(Blackboard blackboard)
        {
            return DefaultScore;
        }

        public override void Execute(BossAIController controller, Blackboard blackboard, float deltaTime)
        {
            controller?.TickFlee(deltaTime);
        }
    }
}
