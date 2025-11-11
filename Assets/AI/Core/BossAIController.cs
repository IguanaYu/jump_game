using System;
using System.Collections.Generic;
using AI.Actions;
using AI.Perception;
using UnityEngine;

namespace AI.Core
{
    /// <summary>
    /// 持有 Boss 黑板、运行感知、评估决策并执行动作的 MonoBehaviour。
    /// </summary>
    [DisallowMultipleComponent]
    public class BossAIController : MonoBehaviour
    {
        [Header("引用")]
        [Tooltip("运行时克隆的黑板预设。可选，未指定时会新建黑板。")]
        [SerializeField] private Blackboard blackboardPreset;
        [Tooltip("描述决策节奏和动作优先级的配置。")]
        [SerializeField] private DecisionProfile decisionProfile;
        [Tooltip("负责将环境数据采样写入黑板的感知执行器。")]
        [SerializeField] private PerceptionRunner perceptionRunner;
        [Tooltip("用于采样血量的可受伤生命组件。")]
        [SerializeField] private DamageableHealth bossHealth;
        [Tooltip("用于距离检测和朝向逻辑的目标变换。")]
        [SerializeField] private Transform playerTarget;
        [Tooltip("用于移动冲量的可选刚体组件。")]
        [SerializeField] private Rigidbody2D body;
        [Tooltip("可选的投射物生成变换，为空时退回到自身变换。")]
        [SerializeField] private Transform projectileSpawnPoint;

        [Header("移动")]
        [Tooltip("巡逻时的移动速度。")]
        [SerializeField, Min(0f)] private float patrolSpeed = 1.5f;
        [Tooltip("自动切换巡逻方向的时间间隔。")]
        [SerializeField, Min(0.1f)] private float patrolTurnInterval = 2f;
        [Tooltip("远离玩家时的移动速度。")]
        [SerializeField, Min(0f)] private float fleeSpeed = 3f;
        [Tooltip("应用刚体速度变化时的融合系数。")]
        [SerializeField, Min(0f)] private float movementResponsiveness = 10f;

        [Header("调试")]
        [Tooltip("用于检视器调试的当前动作标识。")]
        [SerializeField] private BossActionId currentActionId = BossActionId.None;
        [Tooltip("用于快速查看的当前动作名称。")]
        [SerializeField] private string currentActionName = "无";

        private readonly List<ActionBase> runtimeActions = new List<ActionBase>();
        private Blackboard runtimeBlackboard;
        private ActionBase currentAction;
        private float currentActionStartTime;
        private float decisionAccumulator;
        private float patrolTimer;
        private int patrolDirection = 1;

        public Blackboard Blackboard => runtimeBlackboard;
        public DecisionProfile Profile => decisionProfile;
        public Transform PlayerTarget => playerTarget;
        public DamageableHealth Health => bossHealth;
        public Rigidbody2D Body => body;
        public Transform ProjectileSpawn => projectileSpawnPoint != null ? projectileSpawnPoint : transform;
        public ActionBase CurrentAction => currentAction;
        public BossActionId CurrentActionId => currentActionId;

        private void Reset()
        {
            bossHealth = GetComponent<DamageableHealth>();
            body = GetComponent<Rigidbody2D>();
            perceptionRunner = GetComponentInChildren<PerceptionRunner>();
        }

        private void Awake()
        {
            if (bossHealth == null)
            {
                bossHealth = GetComponent<DamageableHealth>();
            }

            if (body == null)
            {
                body = GetComponent<Rigidbody2D>();
            }

            if (perceptionRunner == null)
            {
                perceptionRunner = GetComponentInChildren<PerceptionRunner>();
            }
        }

        private void OnEnable()
        {
            InitializeBlackboard();
            InitializeActions();
            InitializePerception();
            decisionAccumulator = 0f;
        }

        private void OnDisable()
        {
            if (currentAction != null && runtimeBlackboard != null)
            {
                currentAction.OnExit(this, runtimeBlackboard);
            }

            currentAction = null;
            currentActionId = BossActionId.None;
            currentActionName = "无";
        }

        private void Update()
        {
            if (runtimeBlackboard == null || decisionProfile == null || runtimeActions.Count == 0)
            {
                return;
            }

            float deltaTime = Time.deltaTime;
            decisionAccumulator += deltaTime;

            float interval = Mathf.Max(0.01f, decisionProfile.DecisionInterval);
            while (decisionAccumulator >= interval)
            {
                decisionAccumulator -= interval;
                EvaluateActions();
            }

            currentAction?.Execute(this, runtimeBlackboard, deltaTime);
        }

        private void InitializeBlackboard()
        {
            if (blackboardPreset != null)
            {
                runtimeBlackboard = blackboardPreset.CreateRuntimeClone();
            }
            else
            {
                runtimeBlackboard = ScriptableObject.CreateInstance<Blackboard>();
                runtimeBlackboard.ResetRuntime();
            }

            EnsureBlackboardDefaults();
        }

        private void EnsureBlackboardDefaults()
        {
            if (!runtimeBlackboard.HasKey(BlackboardKeys.DistToPlayer))
            {
                runtimeBlackboard.Set(BlackboardKeys.DistToPlayer, float.PositiveInfinity);
            }

            if (!runtimeBlackboard.HasKey(BlackboardKeys.HpPercent))
            {
                runtimeBlackboard.Set(BlackboardKeys.HpPercent, 1f);
            }

            if (!runtimeBlackboard.HasKey(BlackboardKeys.TimeSinceLastShot))
            {
                runtimeBlackboard.Set(BlackboardKeys.TimeSinceLastShot, 999f);
            }

            runtimeBlackboard.Set(BlackboardKeys.CurrentAction, BossActionId.None);
        }

        private void InitializeActions()
        {
            runtimeActions.Clear();

            if (decisionProfile == null)
            {
                return;
            }

            IReadOnlyList<ActionBase> created = decisionProfile.CreateRuntimeActions();
            runtimeActions.AddRange(created);
            SelectFallbackAction();
        }

        private void InitializePerception()
        {
            if (perceptionRunner == null || runtimeBlackboard == null)
            {
                return;
            }

            perceptionRunner.Bind(runtimeBlackboard, this, bossHealth, playerTarget);
        }

        private void EvaluateActions()
        {
            bool currentValid = currentAction != null && currentAction.Precheck(runtimeBlackboard);
            ActionBase bestAction = null;
            float bestScore = float.MinValue;
            ActionBase fallbackAction = null;
            float fallbackScore = float.MinValue;

            for (int i = 0; i < runtimeActions.Count; i++)
            {
                ActionBase action = runtimeActions[i];
                if (action == null)
                {
                    continue;
                }

                if (!action.Precheck(runtimeBlackboard))
                {
                    continue;
                }

                float score = action.Score(runtimeBlackboard);
                if (score > fallbackScore)
                {
                    fallbackScore = score;
                    fallbackAction = action;
                }

                if (score < decisionProfile.EnterThreshold)
                {
                    continue;
                }

                if (score > bestScore)
                {
                    bestScore = score;
                    bestAction = action;
                }
            }

            if (!currentValid)
            {
                if (bestAction == null)
                {
                    bestAction = fallbackAction;
                    if (bestAction == null)
                    {
                        if (currentAction != null)
                        {
                            currentAction.OnExit(this, runtimeBlackboard);
                        }

                        currentAction = null;
                        currentActionId = BossActionId.None;
                        currentActionName = "无";
                        runtimeBlackboard.Set(BlackboardKeys.CurrentAction, BossActionId.None);
                        return;
                    }
                }
            }
            else if (bestAction == null)
            {
                return;
            }

            if (bestAction == null)
            {
                return;
            }

            if (bestAction == currentAction)
            {
                return;
            }

            if (currentValid && currentAction != null)
            {
                float elapsed = Time.time - currentActionStartTime;
                if (elapsed < decisionProfile.MinActionDuration)
                {
                    return;
                }
            }

            SwitchAction(bestAction);
        }

        private void SelectFallbackAction()
        {
            if (runtimeActions.Count == 0)
            {
                currentAction = null;
                currentActionId = BossActionId.None;
                currentActionName = "无";
                runtimeBlackboard.Set(BlackboardKeys.CurrentAction, BossActionId.None);
                return;
            }

            ActionBase firstValid = null;
            for (int i = 0; i < runtimeActions.Count; i++)
            {
                ActionBase candidate = runtimeActions[i];
                if (candidate != null)
                {
                    firstValid = candidate;
                    break;
                }
            }

            if (firstValid == null)
            {
                currentAction = null;
                currentActionId = BossActionId.None;
                currentActionName = "无";
                runtimeBlackboard.Set(BlackboardKeys.CurrentAction, BossActionId.None);
                return;
            }

            SwitchAction(firstValid, true);
        }

        private void SwitchAction(ActionBase nextAction, bool force = false)
        {
            if (nextAction == null || runtimeBlackboard == null)
            {
                return;
            }

            currentAction?.OnExit(this, runtimeBlackboard);

            currentAction = nextAction;
            currentActionId = nextAction.ActionId;
            currentActionName = string.IsNullOrEmpty(nextAction.DisplayName) ? nextAction.ActionId.ToString() : nextAction.DisplayName;
            currentActionStartTime = Time.time;

            runtimeBlackboard.Set(BlackboardKeys.CurrentAction, currentActionId);
            if (!force)
            {
                nextAction.OnEnter(this, runtimeBlackboard);
            }
            else
            {
                nextAction.OnEnter(this, runtimeBlackboard);
            }
        }

        /// <summary>
        /// 应用巡逻行为。由巡逻动作在每帧调用。
        /// </summary>
        public void TickPatrol(float deltaTime)
        {
            patrolTimer += deltaTime;
            if (patrolTimer >= patrolTurnInterval)
            {
                patrolTimer = 0f;
                patrolDirection *= -1;
            }

            Vector2 direction = new Vector2(patrolDirection, 0f);
            ApplyMovement(direction, patrolSpeed, deltaTime);
        }

        /// <summary>
        /// 通过远离玩家来执行逃离行为。
        /// </summary>
        public void TickFlee(float deltaTime)
        {
            if (playerTarget == null)
            {
                return;
            }

            Vector3 worldDirection = transform.position - playerTarget.position;
            worldDirection.z = 0f;
            worldDirection.y = 0f;
            ApplyMovement(worldDirection, fleeSpeed, deltaTime);
        }

        /// <summary>
        /// 若有可用目标，则转向玩家。
        /// </summary>
        public void FacePlayer()
        {
            if (playerTarget == null)
            {
                return;
            }

            Vector3 scale = transform.localScale;
            float direction = Mathf.Sign(playerTarget.position.x - transform.position.x);
            if (Mathf.Approximately(direction, 0f))
            {
                direction = 1f;
            }

            scale.x = Mathf.Abs(scale.x) * Mathf.Sign(direction);
            transform.localScale = scale;
        }

        /// <summary>
        /// 通过刚体或直接平移应用移动。
        /// </summary>
        public void ApplyMovement(Vector2 direction, float speed, float deltaTime)
        {
            if (direction.sqrMagnitude < 0.0001f || speed <= 0f)
            {
                if (body != null)
                {
                    body.velocity = new Vector2(Mathf.MoveTowards(body.velocity.x, 0f, movementResponsiveness * deltaTime), body.velocity.y);
                }
                return;
            }

            Vector2 desiredVelocity = direction.normalized * speed;
            if (body != null)
            {
                Vector2 velocity = body.velocity;
                velocity = Vector2.Lerp(velocity, new Vector2(desiredVelocity.x, velocity.y), Mathf.Clamp01(movementResponsiveness * deltaTime));
                body.velocity = velocity;
            }
            else
            {
                Vector3 displacement = (Vector3)desiredVelocity * deltaTime;
                transform.position += displacement;
            }
        }

        /// <summary>
        /// 获取用于调试和绘制辅助图的射击距离设置。
        /// </summary>
        public float GetShootRange()
        {
            if (decisionProfile == null)
            {
                return 0f;
            }

            foreach (ActionBase action in decisionProfile.Actions)
            {
                if (action is ShootAction shootAction && shootAction.Skill != null)
                {
                    return shootAction.Skill.Range;
                }
            }

            return 0f;
        }

        /// <summary>
        /// 重置巡逻方向，适用于 Boss 刷新或阶段切换时。
        /// </summary>
        public void ResetPatrolDirection(int direction = 1)
        {
            patrolDirection = Math.Sign(direction);
            if (patrolDirection == 0)
            {
                patrolDirection = 1;
            }

            patrolTimer = 0f;
        }
    }
}
