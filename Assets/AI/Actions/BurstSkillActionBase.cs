using System.Collections.Generic;
using AI.Core;
using UnityEngine;

namespace AI.Actions
{
    /// <summary>
    /// Shared helper base class that handles burst-style skill execution and cooldown tracking.
    /// </summary>
    public abstract class BurstSkillActionBase : ActionBase
    {
        [Header("Burst Settings")]
        [Tooltip("Priority score used when the action becomes eligible.")]
        [SerializeField, Range(0f, 1f)] private float score = 0.8f;
        [Tooltip("Seconds to wait before the skill may be triggered again.")]
        [SerializeField, Min(0f)] private float cooldown = 5f;
        [Tooltip("Number of projectiles released in a burst.")]
        [SerializeField, Min(1)] private int shotsPerBurst = 3;
        [Tooltip("Seconds between consecutive shots in the burst.")]
        [SerializeField, Min(0f)] private float shotInterval = 1f;

        private int shotsRemaining;
        private float shotTimer;
        private bool hasCompletedBurst;

        protected abstract string SkillId { get; }
        protected abstract BossActionId ActionIdInternal { get; }
        protected abstract bool IsPhaseAllowed(int phase);
        protected virtual bool AdditionalPrecheck(Blackboard blackboard, Dictionary<string, SkillRuntimeState> states, SkillRuntimeState state)
        {
            return true;
        }

        protected abstract void FireShot(BossAIController controller);

        protected virtual void OnBurstStarted(BossAIController controller, Blackboard blackboard)
        {
        }

        protected virtual void OnBurstCompleted(BossAIController controller, Blackboard blackboard)
        {
        }

        public override BossActionId ActionId => ActionIdInternal;

        public override bool Precheck(Blackboard blackboard)
        {
            if (blackboard == null)
            {
                return false;
            }

            int phase = Mathf.Max(1, blackboard.Get(BlackboardKeys.Phase, 1));
            if (!IsPhaseAllowed(phase))
            {
                return false;
            }

            Dictionary<string, SkillRuntimeState> states = BlackboardSkillUtility.GetSkillStates(blackboard);
            SkillRuntimeState state = BlackboardSkillUtility.GetState(states, SkillId);

            if (state.IsActive)
            {
                return true;
            }

            if (state.CooldownRemaining > 0f)
            {
                return false;
            }

            return AdditionalPrecheck(blackboard, states, state);
        }

        public override float Score(Blackboard blackboard)
        {
            return score;
        }

        public override void OnEnter(BossAIController controller, Blackboard blackboard)
        {
            Dictionary<string, SkillRuntimeState> states = BlackboardSkillUtility.GetSkillStates(blackboard);
            SkillRuntimeState state = BlackboardSkillUtility.GetState(states, SkillId);
            state.IsActive = true;
            BlackboardSkillUtility.SetState(states, SkillId, state);
            BlackboardSkillUtility.UpdateAnySkillActive(states, blackboard);

            shotsRemaining = Mathf.Max(1, shotsPerBurst);
            shotTimer = 0f;
            hasCompletedBurst = false;

            OnBurstStarted(controller, blackboard);
        }

        public override void OnExit(BossAIController controller, Blackboard blackboard)
        {
            Dictionary<string, SkillRuntimeState> states = BlackboardSkillUtility.GetSkillStates(blackboard);
            SkillRuntimeState state = BlackboardSkillUtility.GetState(states, SkillId);

            if (state.IsActive)
            {
                state.IsActive = false;
                state.CooldownRemaining = Mathf.Max(state.CooldownRemaining, cooldown);
                BlackboardSkillUtility.SetState(states, SkillId, state);
                BlackboardSkillUtility.UpdateAnySkillActive(states, blackboard);

                if (!hasCompletedBurst)
                {
                    OnBurstCompleted(controller, blackboard);
                }
            }

            shotsRemaining = 0;
            shotTimer = 0f;
            hasCompletedBurst = false;
        }

        public override void Execute(BossAIController controller, Blackboard blackboard, float deltaTime)
        {
            if (controller == null || blackboard == null)
            {
                return;
            }

            Dictionary<string, SkillRuntimeState> states = BlackboardSkillUtility.GetSkillStates(blackboard);
            SkillRuntimeState state = BlackboardSkillUtility.GetState(states, SkillId);
            if (!state.IsActive)
            {
                return;
            }

            shotTimer -= deltaTime;
            if (shotTimer <= 0f && shotsRemaining > 0)
            {
                FireShot(controller);
                shotsRemaining--;

                if (shotsRemaining > 0)
                {
                    shotTimer = shotInterval;
                }
                else
                {
                    state.IsActive = false;
                    state.CooldownRemaining = cooldown;
                    BlackboardSkillUtility.SetState(states, SkillId, state);
                    BlackboardSkillUtility.UpdateAnySkillActive(states, blackboard);
                    hasCompletedBurst = true;
                    OnBurstCompleted(controller, blackboard);
                }
            }
            else
            {
                BlackboardSkillUtility.SetState(states, SkillId, state);
            }
        }
    }
}
