using System.Collections.Generic;
using UnityEngine;

namespace AI.Core
{
    /// <summary>
    /// 配置 Boss AI 的决策节奏和动作优先级顺序。
    /// </summary>
    [CreateAssetMenu(fileName = "DecisionProfile", menuName = "AI/Decision Profile")]
    public class DecisionProfile : ScriptableObject
    {
        [Header("节奏")]
        [Tooltip("两次决策评估之间的时间间隔（秒）。")]
        [SerializeField, Min(0.01f)]
        private float decisionInterval = 0.1f;

        [Tooltip("切换到新动作前必须经过的最短时间。")]
        [SerializeField, Min(0f)]
        private float minActionDuration = 0.3f;

        [Tooltip("动作被激活所需的最低分数。")]
        [SerializeField, Range(0f, 1f)]
        private float enterThreshold = 0.5f;

        [Header("优先级")]
        [Tooltip("按优先级从高到低评估的动作资源。")]
        [SerializeField]
        private List<ActionBase> actions = new List<ActionBase>();

        private readonly List<ActionBase> runtimeActions = new List<ActionBase>();

        public float DecisionInterval => decisionInterval;
        public float MinActionDuration => minActionDuration;
        public float EnterThreshold => enterThreshold;

        /// <summary>
        /// 按优先级顺序返回配置的动作资源（自动忽略空条目）。
        /// </summary>
        public IReadOnlyList<ActionBase> Actions => actions;

        /// <summary>
        /// 为配置的动作创建运行时实例，避免 Boss 之间共享状态。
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
