using AI.Core;
using UnityEngine;

namespace AI.Skills
{
    /// <summary>
    /// Basic projectile shooting skill with configurable range and cooldown.
    /// </summary>
    [CreateAssetMenu(fileName = "ShootSkill", menuName = "AI/Skills/Shoot")]
    public class ShootSkill : SkillBase
    {
        [Tooltip("Maximum distance at which the skill may fire.")]
        [SerializeField, Min(0f)] private float range = 10f;
        [Tooltip("Seconds before the skill can be used again.")]
        [SerializeField, Min(0f)] private float cooldown = 0.6f;
        [Tooltip("Projectile prefab spawned when the skill executes.")]
        [SerializeField] private GameObject projectilePrefab;
        [Tooltip("Initial projectile speed if a rigidbody is present.")]
        [SerializeField, Min(0f)] private float projectileSpeed = 12f;
        [Tooltip("Local offset from the projectile spawn transform.")]
        [SerializeField] private Vector2 spawnOffset = Vector2.zero;

        public float Range => range;
        public float Cooldown => cooldown;

        public override bool TryExecute(BossAIController controller, Blackboard blackboard)
        {
            if (controller == null)
            {
                return false;
            }

            Transform spawn = controller.ProjectileSpawn;
            Vector3 spawnPosition = spawn != null ? spawn.position : controller.transform.position;
            spawnPosition += (Vector3)spawnOffset;

            Vector3 direction = Vector3.right;
            if (controller.PlayerTarget != null)
            {
                direction = controller.PlayerTarget.position - spawnPosition;
                direction.z = 0f;
                if (direction.sqrMagnitude > 0.0001f)
                {
                    direction.Normalize();
                }
                else
                {
                    direction = Vector3.right;
                }
            }

            if (projectilePrefab == null)
            {
                return true;
            }

            Quaternion rotation = direction.sqrMagnitude > 0.0001f
                ? Quaternion.LookRotation(Vector3.forward, direction)
                : Quaternion.identity;

            GameObject instance = Object.Instantiate(projectilePrefab, spawnPosition, rotation);
            Rigidbody2D projectileBody = instance.GetComponent<Rigidbody2D>();
            if (projectileBody != null)
            {
                projectileBody.velocity = (Vector2)(direction * projectileSpeed);
            }

            return true;
        }
    }
}
