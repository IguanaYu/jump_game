using AI.Core;
using UnityEngine;

namespace AI.Perception
{
    /// <summary>
    /// Samples environment data at a configurable cadence and writes results into the blackboard.
    /// </summary>
    [DisallowMultipleComponent]
    public class PerceptionRunner : MonoBehaviour
    {
        [Tooltip("Configuration asset controlling perception cadence and auto-acquire behaviour.")]
        [SerializeField] private PerceptionConfig config;

        private Blackboard blackboard;
        private BossAIController controller;
        private DamageableHealth health;
        private Transform player;

        private float accumulator;

        public void Bind(Blackboard runtimeBlackboard, BossAIController owner, DamageableHealth bossHealth, Transform playerTransform)
        {
            blackboard = runtimeBlackboard;
            controller = owner;
            health = bossHealth != null ? bossHealth : owner != null ? owner.Health : null;
            player = playerTransform != null ? playerTransform : owner != null ? owner.PlayerTarget : null;
            accumulator = 0f;
        }

        private void Update()
        {
            if (blackboard == null)
            {
                return;
            }

            float deltaTime = Time.deltaTime;
            accumulator += deltaTime;

            float elapsed = blackboard.Get(BlackboardKeys.TimeSinceLastShot, 0f) + deltaTime;
            blackboard.Set(BlackboardKeys.TimeSinceLastShot, elapsed);

            float interval = config != null ? Mathf.Max(0.01f, config.UpdateInterval) : Time.deltaTime;
            if (accumulator < interval)
            {
                return;
            }

            accumulator = 0f;
            SamplePerception();
        }

        private void SamplePerception()
        {
            if (player == null)
            {
                TryAcquirePlayer();
            }

            float distance = float.PositiveInfinity;
            if (player != null)
            {
                Vector3 offset = player.position - transform.position;
                if (config == null || config.UseHorizontalDistance)
                {
                    offset.y = 0f;
                }

                distance = offset.magnitude;
            }

            blackboard.Set(BlackboardKeys.DistToPlayer, distance);

            DamageableHealth targetHealth = health != null ? health : controller != null ? controller.Health : null;
            if (targetHealth != null && targetHealth.MaxHealth > 0)
            {
                float hpPercent = Mathf.Clamp01((float)targetHealth.CurrentHealth / targetHealth.MaxHealth);
                blackboard.Set(BlackboardKeys.HpPercent, hpPercent);
            }
        }

        private void TryAcquirePlayer()
        {
            if (controller != null && controller.PlayerTarget != null)
            {
                player = controller.PlayerTarget;
                return;
            }

            if (config == null || config.AutoAcquireRadius <= 0f)
            {
                return;
            }

            Collider2D hit = Physics2D.OverlapCircle(transform.position, config.AutoAcquireRadius, config.PlayerMask);
            if (hit != null)
            {
                player = hit.transform;
            }
        }
    }
}
