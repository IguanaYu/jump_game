using UnityEngine;

namespace AI.Core
{
    /// <summary>
    /// 供动作调用的数据驱动 Boss 技能基类。
    /// </summary>
    public abstract class SkillBase : ScriptableObject
    {
        /// <summary>
        /// 用于调试显示的友好名称。
        /// </summary>
        public virtual string DisplayName => name;

        /// <summary>
        /// 尝试执行技能。技能完成动作时返回 true。
        /// </summary>
        public abstract bool TryExecute(BossAIController controller, Blackboard blackboard);
    }
}
