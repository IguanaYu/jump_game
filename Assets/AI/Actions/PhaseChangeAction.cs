using System.Collections.Generic;
using AI.Core;
using UnityEngine;

namespace AI.Actions
{
    /// <summary>
    /// Triggers the transition into the second boss phase when the HP threshold is met.
    /// </summary>
    [CreateAssetMenu(fileName = "PhaseChangeAction", menuName = "AI/Actions/Phase Change")]
    public class PhaseChangeAction : ActionBase
    {
        [Tooltip("Priority score applied when the action becomes available.")]
        [SerializeField, Range(0f, 1f)] private float score = 1f;

        public override BossActionId ActionId => BossActionId.PhaseChange;

        public override bool Precheck(Blackboard blackboard)
        {
            if (blackboard == null)
            {
                return false;
            }

            int phase = Mathf.Max(1, blackboard.Get(BlackboardKeys.Phase, 1));
            if (phase >= 2)
            {
                return false;
            }

            if (!blackboard.Get(BlackboardKeys.PhaseShiftReady, false))
            {
                return false;
            }

            Dictionary<string, SkillRuntimeState> states = BlackboardSkillUtility.GetSkillStates(blackboard);
            SkillRuntimeState state = BlackboardSkillUtility.GetState(states, BossSkillIds.PhaseShift);
            return !state.Consumed;
        }

        public override float Score(Blackboard blackboard)
        {
            return score;
        }

        public override void Execute(BossAIController controller, Blackboard blackboard, float deltaTime)
        {
            if (blackboard == null)
            {
                return;
            }

            Dictionary<string, SkillRuntimeState> states = BlackboardSkillUtility.GetSkillStates(blackboard);
            SkillRuntimeState phaseState = BlackboardSkillUtility.GetState(states, BossSkillIds.PhaseShift);
            phaseState.Consumed = true;
            phaseState.IsActive = false;
            phaseState.CooldownRemaining = float.PositiveInfinity;
            BlackboardSkillUtility.SetState(states, BossSkillIds.PhaseShift, phaseState);

            // Ensure any phase-one skills terminate cleanly so the new phase starts without lingering cooldowns.
            ClearPhaseOneSkillStates(states, BossSkillIds.Phase1Burst);
            ClearPhaseOneSkillStates(states, BossSkillIds.Phase1TopDown);

            blackboard.Set(BlackboardKeys.Phase, 2);
            blackboard.Set(BlackboardKeys.PhaseShiftReady, false);
            BlackboardSkillUtility.UpdateAnySkillActive(states, blackboard);

            controller?.ResetPatrolDirection();
        }

        private static void ClearPhaseOneSkillStates(Dictionary<string, SkillRuntimeState> states, string skillId)
        {
            if (!states.TryGetValue(skillId, out SkillRuntimeState state))
            {
                return;
            }

            state.IsActive = false;
            state.CooldownRemaining = 0f;
            BlackboardSkillUtility.SetState(states, skillId, state);
        }
    }
}
