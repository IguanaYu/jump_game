using System.Collections.Generic;

namespace AI.Core
{
    /// <summary>
    /// Helper utilities for working with skill runtime state stored on the AI blackboard.
    /// </summary>
    public static class BlackboardSkillUtility
    {
        /// <summary>
        /// Retrieves the dictionary that stores per-skill runtime state, creating it if necessary.
        /// </summary>
        public static Dictionary<string, SkillRuntimeState> GetSkillStates(Blackboard blackboard)
        {
            Dictionary<string, SkillRuntimeState> states = blackboard.Get(BlackboardKeys.SkillStates, default(Dictionary<string, SkillRuntimeState>));
            if (states == null)
            {
                states = new Dictionary<string, SkillRuntimeState>();
                blackboard.Set(BlackboardKeys.SkillStates, states);
            }

            return states;
        }

        /// <summary>
        /// Retrieves the runtime state entry for <paramref name="skillId"/>, creating it if missing.
        /// </summary>
        public static SkillRuntimeState GetState(Dictionary<string, SkillRuntimeState> states, string skillId)
        {
            if (!states.TryGetValue(skillId, out SkillRuntimeState state))
            {
                state = new SkillRuntimeState
                {
                    CooldownRemaining = 0f,
                    IsActive = false,
                    Consumed = false
                };
                states[skillId] = state;
            }

            return state;
        }

        /// <summary>
        /// Stores the provided <paramref name="state"/> for <paramref name="skillId"/>.
        /// </summary>
        public static void SetState(Dictionary<string, SkillRuntimeState> states, string skillId, SkillRuntimeState state)
        {
            states[skillId] = state;
        }

        /// <summary>
        /// Recomputes the <see cref="BlackboardKeys.AnySkillActive"/> flag based on all tracked skills.
        /// </summary>
        public static void UpdateAnySkillActive(Dictionary<string, SkillRuntimeState> states, Blackboard blackboard)
        {
            bool anyActive = false;
            foreach (KeyValuePair<string, SkillRuntimeState> entry in states)
            {
                if (entry.Value.IsActive)
                {
                    anyActive = true;
                    break;
                }
            }

            blackboard.Set(BlackboardKeys.AnySkillActive, anyActive);
        }
    }
}
