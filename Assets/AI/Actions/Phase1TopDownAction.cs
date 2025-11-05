using AI.Core;
using UnityEngine;

namespace AI.Actions
{
    /// <summary>
    /// Phase 1 attack that rains projectiles from above the battlefield.
    /// </summary>
    [CreateAssetMenu(fileName = "Phase1TopDownAction", menuName = "AI/Actions/Phase 1 Top Down")]
    public class Phase1TopDownAction : BurstSkillActionBase
    {
        [Header("Projectile")]
        [Tooltip("Projectile prefab spawned for each shot in the burst.")]
        [SerializeField] private GameObject projectilePrefab;
        [Tooltip("Speed applied to the projectile rigidbody (if present).")]
        [SerializeField, Min(0f)] private float projectileSpeed = 12f;
        [Tooltip("World offset applied relative to the boss transform for the spawn position.")]
        [SerializeField] private Vector2 spawnOffset = new Vector2(0f, 8f);
        [Tooltip("When enabled the projectile spawn X coordinate tracks the player position.")]
        [SerializeField] private bool alignToPlayerX = true;

        protected override string SkillId => BossSkillIds.Phase1TopDown;
        protected override BossActionId ActionIdInternal => BossActionId.Phase1TopDown;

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

            Vector3 basePosition = controller.transform.position;
            Vector3 spawnPosition = basePosition + new Vector3(spawnOffset.x, spawnOffset.y, 0f);

            if (alignToPlayerX && controller.PlayerTarget != null)
            {
                spawnPosition.x = controller.PlayerTarget.position.x + spawnOffset.x;
            }

            GameObject instance = Object.Instantiate(projectilePrefab, spawnPosition, Quaternion.identity);
            Rigidbody2D body = instance.GetComponent<Rigidbody2D>();
            if (body != null)
            {
                body.velocity = Vector2.down * projectileSpeed;
            }
        }
    }
}
