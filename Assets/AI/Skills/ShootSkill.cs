using AI.Core;
using UnityEngine;

namespace AI.Skills
{
    /// <summary>
    /// 带有可配置射程和冷却时间的基础投射物技能。
    /// </summary>
    [CreateAssetMenu(fileName = "ShootSkill", menuName = "AI/Skills/Shoot")]
    public class ShootSkill : SkillBase
    {
        [Tooltip("技能可施放的最大距离。")]
        [SerializeField, Min(0f)] private float range = 10f;
        [Tooltip("技能再次可用前需要的秒数。")]
        [SerializeField, Min(0f)] private float cooldown = 0.6f;
        [Tooltip("技能执行时生成的投射物预制体。")]
        [SerializeField] private GameObject projectilePrefab;
        [Tooltip("存在刚体时投射物的初始速度。")]
        [SerializeField, Min(0f)] private float projectileSpeed = 12f;
        [Tooltip("相对于投射物生成变换的本地偏移。")]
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
