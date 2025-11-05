using System;

namespace AI.Core
{
    /// <summary>
    /// Lightweight runtime state used to track skill cooldowns and execution flags on the blackboard.
    /// </summary>
    [Serializable]
    public struct SkillRuntimeState
    {
        /// <summary>
        /// Remaining cooldown in seconds before the skill may be triggered again.
        /// </summary>
        public float CooldownRemaining;

        /// <summary>
        /// True while the skill is actively executing (used to gate other actions such as patrol).
        /// </summary>
        public bool IsActive;

        /// <summary>
        /// Optional flag for one-shot skills (e.g. phase shifts) to mark that they have been consumed.
        /// </summary>
        public bool Consumed;
    }
}
