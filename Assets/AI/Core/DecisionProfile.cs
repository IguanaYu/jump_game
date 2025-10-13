using System.Collections.Generic;
using UnityEngine;

namespace AI.Core
{
    /// <summary>
    /// Configures decision timing and ordered action priorities for a boss AI.
    /// </summary>
    [CreateAssetMenu(fileName = "DecisionProfile", menuName = "AI/Decision Profile")]
    public class DecisionProfile : ScriptableObject
    {
        [Header("Timing")]
        [Tooltip("Interval in seconds between decision evaluations.")]
        [SerializeField, Min(0.01f)]
        private float decisionInterval = 0.1f;

        [Tooltip("Minimum time that must elapse before switching to a new action.")]
        [SerializeField, Min(0f)]
        private float minActionDuration = 0.3f;

        [Tooltip("Minimum score required for an action to become active.")]
        [SerializeField, Range(0f, 1f)]
        private float enterThreshold = 0.5f;

        [Header("Priorities")]
        [Tooltip("Action assets evaluated from highest to lowest priority.")]
        [SerializeField]
        private List<ActionBase> actions = new List<ActionBase>();

        private readonly List<ActionBase> runtimeActions = new List<ActionBase>();

        public float DecisionInterval => decisionInterval;
        public float MinActionDuration => minActionDuration;
        public float EnterThreshold => enterThreshold;

        /// <summary>
        /// Returns the configured action assets in priority order (null entries stripped).
        /// </summary>
        public IReadOnlyList<ActionBase> Actions => actions;

        /// <summary>
        /// Creates runtime instances of configured actions to avoid shared state across bosses.
        /// </summary>
        public IReadOnlyList<ActionBase> CreateRuntimeActions()
        {
            runtimeActions.Clear();

            for (int i = 0; i < actions.Count; i++)
            {
                ActionBase asset = actions[i];
                if (asset == null)
                {
                    continue;
                }

                ActionBase clone = Instantiate(asset);
                clone.hideFlags = HideFlags.HideAndDontSave;
                runtimeActions.Add(clone);
            }

            return runtimeActions;
        }
    }
}
