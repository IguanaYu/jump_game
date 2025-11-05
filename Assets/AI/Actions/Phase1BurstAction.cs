using AI.Core;
using UnityEngine;

namespace AI.Actions
{
    /// <summary>
    /// Phase 1 attack that fires a forward-facing burst at the player.
    /// </summary>
    [CreateAssetMenu(fileName = "Phase1BurstAction", menuName = "AI/Actions/Phase 1 Burst")]
    public class Phase1BurstAction : BurstSkillActionBase
    {
        [Header("Projectile")]
        [Tooltip("Projectile prefab spawned for each shot in the burst.")]
        [SerializeField] private GameObject projectilePrefab;
        [Tooltip("Speed applied to the projectile rigidbody (if present).")]
        [SerializeField, Min(0f)] private float projectileSpeed = 12f;
        [Tooltip("Local offset applied from the boss projectile spawn transform.")]
        [SerializeField] private Vector2 spawnOffset = Vector2.zero;

        protected override string SkillId => BossSkillIds.Phase1Burst;
        protected override BossActionId ActionIdInternal => BossActionId.Phase1Burst;

        protected override bool IsPhaseAllowed(int phase)
        {
            return phase == 1;
        }

        protected override void FireShot(BossAIController controller)
        {
            if (projectilePrefab == null || controller == null)
            {
                return;
            }

            controller.FacePlayer();

            Transform spawn = controller.ProjectileSpawn;
            Vector3 spawnPosition = (spawn != null ? spawn.position : controller.transform.position) + (Vector3)spawnOffset;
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

            GameObject instance = Object.Instantiate(projectilePrefab, spawnPosition, rotation);
            Rigidbody2D body = instance.GetComponent<Rigidbody2D>();
            if (body != null)
            {
                body.velocity = (Vector2)(direction * projectileSpeed);
            }
        }
    }
}
