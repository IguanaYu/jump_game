using UnityEngine;

namespace AI.Core
{
    /// <summary>
    /// Identifiers for boss actions that can be written back into the blackboard.
    /// </summary>
    public enum BossActionId
    {
        None = 0,
        Patrol = 1,
        Shoot = 2,
        Flee = 3,
        PhaseChange = 4,
        Phase1Burst = 5,
        Phase1TopDown = 6,
        Phase2Combined = 7
    }

    /// <summary>
    /// Base ScriptableObject for data-driven AI actions.
    /// </summary>
    public abstract class ActionBase : ScriptableObject
    {
        /// <summary>
        /// Friendly name shown in the inspector and debug readouts.
        /// </summary>
        public virtual string DisplayName => name;

        /// <summary>
        /// Identifier for the action, written back to the blackboard on selection.
        /// </summary>
        public abstract BossActionId ActionId { get; }

        /// <summary>
        /// Performs quick eligibility checks against the blackboard. Return false to skip this action for the current decision.
        /// </summary>
        public abstract bool Precheck(Blackboard blackboard);

        /// <summary>
        /// Returns a priority score for this action once the precheck passes.
        /// Higher scores are favoured when exceeding the decision profile threshold.
        /// </summary>
        public abstract float Score(Blackboard blackboard);

        /// <summary>
        /// Executes behaviour each frame when this action is active.
        /// </summary>
        public abstract void Execute(BossAIController controller, Blackboard blackboard, float deltaTime);

        /// <summary>
        /// Optional callback invoked when an action becomes the current action.
        /// </summary>
        public virtual void OnEnter(BossAIController controller, Blackboard blackboard)
        {
        }

        /// <summary>
        /// Optional callback invoked when the action is replaced by another.
        /// </summary>
        public virtual void OnExit(BossAIController controller, Blackboard blackboard)
        {
        }
    }
}
