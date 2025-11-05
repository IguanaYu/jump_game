using AI.Core;
using UnityEngine;

namespace AI.Actions
{
    /// <summary>
    /// Phase 2 attack that combines the forward burst and top-down rain simultaneously.
    /// </summary>
    [CreateAssetMenu(fileName = "Phase2CombinedAction", menuName = "AI/Actions/Phase 2 Combined")]
    public class Phase2CombinedAction : BurstSkillActionBase
    {
        [Header("Forward Projectile")]
        [SerializeField] private GameObject forwardProjectilePrefab;
        [SerializeField, Min(0f)] private float forwardProjectileSpeed = 12f;
        [SerializeField] private Vector2 forwardSpawnOffset = Vector2.zero;

        [Header("Top Down Projectile")]
        [SerializeField] private GameObject topDownProjectilePrefab;
        [SerializeField, Min(0f)] private float topDownProjectileSpeed = 12f;
        [SerializeField] private Vector2 topDownSpawnOffset = new Vector2(0f, 8f);
        [SerializeField] private bool alignTopDownToPlayerX = true;

        protected override string SkillId => BossSkillIds.Phase2Combined;
        protected override BossActionId ActionIdInternal => BossActionId.Phase2Combined;

        protected override bool IsPhaseAllowed(int phase)
        {
            return phase >= 2;
        }

        protected override void FireShot(BossAIController controller)
        {
            if (controller == null)
            {
                return;
            }

            FireForward(controller);
            FireTopDown(controller);
        }

        private void FireForward(BossAIController controller)
        {
            if (forwardProjectilePrefab == null)
            {
                return;
            }

            controller.FacePlayer();

            Transform spawn = controller.ProjectileSpawn;
            Vector3 spawnPosition = (spawn != null ? spawn.position : controller.transform.position) + (Vector3)forwardSpawnOffset;
            Vector3 direction = controller.PlayerTarget != null
                ? controller.PlayerTarget.position - spawnPosition
                : controller.transform.right;
            direction.z = 0f;

            if (direction.sqrMagnitude < 0.0001f)
            {
                direction = controller.transform.right;
            }
            else
            {
                direction.Normalize();
            }

            Quaternion rotation = direction.sqrMagnitude > 0.0001f
                ? Quaternion.LookRotation(Vector3.forward, direction)
                : Quaternion.identity;

            GameObject instance = Object.Instantiate(forwardProjectilePrefab, spawnPosition, rotation);
            Rigidbody2D body = instance.GetComponent<Rigidbody2D>();
            if (body != null)
            {
                body.velocity = (Vector2)(direction * forwardProjectileSpeed);
            }
        }

        private void FireTopDown(BossAIController controller)
        {
            if (topDownProjectilePrefab == null)
            {
                return;
            }

            Vector3 basePosition = controller.transform.position;
            Vector3 spawnPosition = basePosition + new Vector3(topDownSpawnOffset.x, topDownSpawnOffset.y, 0f);

            if (alignTopDownToPlayerX && controller.PlayerTarget != null)
            {
                spawnPosition.x = controller.PlayerTarget.position.x + topDownSpawnOffset.x;
            }

            GameObject instance = Object.Instantiate(topDownProjectilePrefab, spawnPosition, Quaternion.identity);
            Rigidbody2D body = instance.GetComponent<Rigidbody2D>();
            if (body != null)
            {
                body.velocity = Vector2.down * topDownProjectileSpeed;
            }
        }
    }
}
