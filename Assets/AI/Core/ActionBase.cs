using UnityEngine;

namespace AI.Core
{
    /// <summary>
    /// 可以写回黑板的 Boss 动作标识符。
    /// </summary>
    public enum BossActionId
    {
        None = 0,
        Patrol = 1,
        Shoot = 2,
        Flee = 3,
        PhaseChange = 4
    }

    /// <summary>
    /// 面向数据驱动 AI 动作的基础 ScriptableObject。
    /// </summary>
    public abstract class ActionBase : ScriptableObject
    {
        /// <summary>
        /// 在检视器和调试输出中显示的友好名称。
        /// </summary>
        public virtual string DisplayName => name;

        /// <summary>
        /// 动作的标识符，被选中时会写回黑板。
        /// </summary>
        public abstract BossActionId ActionId { get; }

        /// <summary>
        /// 针对黑板执行快速可用性检查。返回 false 可在当前决策中跳过该动作。
        /// </summary>
        public abstract bool Precheck(Blackboard blackboard);

        /// <summary>
        /// 预检通过后返回该动作的优先级分数。
        /// 当超过决策配置阈值时，较高分数会被优先选取。
        /// </summary>
        public abstract float Score(Blackboard blackboard);

        /// <summary>
        /// 当该动作处于激活状态时，每帧执行对应行为。
        /// </summary>
        public abstract void Execute(BossAIController controller, Blackboard blackboard, float deltaTime);

        /// <summary>
        /// 当动作成为当前动作时调用的可选回调。
        /// </summary>
        public virtual void OnEnter(BossAIController controller, Blackboard blackboard)
        {
        }

        /// <summary>
        /// 当动作被其他动作替换时调用的可选回调。
        /// </summary>
        public virtual void OnExit(BossAIController controller, Blackboard blackboard)
        {
        }
    }
}
