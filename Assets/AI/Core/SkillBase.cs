using UnityEngine;

namespace AI.Core
{
    /// <summary>
    /// Base class for data-driven boss skills that actions can invoke.
    /// </summary>
    public abstract class SkillBase : ScriptableObject
    {
        /// <summary>
        /// Friendly name for debugging purposes.
        /// </summary>
        public virtual string DisplayName => name;

        /// <summary>
        /// Attempts to execute the skill. Returns true when the skill performed its action.
        /// </summary>
        public abstract bool TryExecute(BossAIController controller, Blackboard blackboard);
    }
}
