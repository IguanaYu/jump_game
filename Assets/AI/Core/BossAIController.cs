using System;
using System.Collections.Generic;
using AI.Actions;
using AI.Perception;
using UnityEngine;

namespace AI.Core
{
    /// <summary>
    /// MonoBehaviour that owns a boss blackboard, runs perceptions, evaluates decisions, and executes actions.
    /// </summary>
    [DisallowMultipleComponent]
    public class BossAIController : MonoBehaviour
    {
        [Header("References")]
        [Tooltip("Blackboard preset that will be cloned at runtime. Optional – a fresh blackboard will be created if omitted.")]
        [SerializeField] private Blackboard blackboardPreset;
        [Tooltip("Decision profile describing timing and action priority.")]
        [SerializeField] private DecisionProfile decisionProfile;
        [Tooltip("Perception runner responsible for sampling environment data into the blackboard.")]
        [SerializeField] private PerceptionRunner perceptionRunner;
        [Tooltip("Damageable health component used for HP sampling.")]
        [SerializeField] private DamageableHealth bossHealth;
        [Tooltip("Target transform used for range checks and facing logic.")]
        [SerializeField] private Transform playerTarget;
        [Tooltip("Optional rigidbody for movement impulses.")]
        [SerializeField] private Rigidbody2D body;
        [Tooltip("Optional projectile spawn transform. Falls back to this transform when null.")]
        [SerializeField] private Transform projectileSpawnPoint;

        [Header("Movement")]
        [Tooltip("Speed while patrolling.")]
        [SerializeField, Min(0f)] private float patrolSpeed = 1.5f;
        [Tooltip("Time between automatic patrol direction swaps.")]
        [SerializeField, Min(0.1f)] private float patrolTurnInterval = 2f;
        [Tooltip("Speed while fleeing away from the player.")]
        [SerializeField, Min(0f)] private float fleeSpeed = 3f;
        [Tooltip("Blend factor when applying rigidbody velocity changes.")]
        [SerializeField, Min(0f)] private float movementResponsiveness = 10f;

        [Header("Debug")]
        [Tooltip("Current action identifier for inspector debugging.")]
        [SerializeField] private BossActionId currentActionId = BossActionId.None;
        [Tooltip("Current action name for quick inspection.")]
        [SerializeField] private string currentActionName = "None";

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
            currentActionName = "None";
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

            if (!runtimeBlackboard.HasKey(BlackboardKeys.SkillStates))
            {
                runtimeBlackboard.Set(BlackboardKeys.SkillStates, new Dictionary<string, SkillRuntimeState>());
            }

            if (!runtimeBlackboard.HasKey(BlackboardKeys.AnySkillActive))
            {
                runtimeBlackboard.Set(BlackboardKeys.AnySkillActive, false);
            }

            if (!runtimeBlackboard.HasKey(BlackboardKeys.Phase))
            {
                runtimeBlackboard.Set(BlackboardKeys.Phase, 1);
            }

            if (!runtimeBlackboard.HasKey(BlackboardKeys.PhaseShiftReady))
            {
                runtimeBlackboard.Set(BlackboardKeys.PhaseShiftReady, false);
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
                        currentActionName = "None";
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
                currentActionName = "None";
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
                currentActionName = "None";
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
        /// Applies patrol behaviour. Called by the patrol action each frame.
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
        /// Applies flee behaviour by moving away from the player.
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
        /// Faces towards the player target if available.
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
        /// Applies movement either via rigidbody or direct transform translation.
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
        /// Retrieves the configured shoot range for gizmos and debugging.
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
        /// Resets the patrol direction, useful when the boss spawns or phase changes.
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
