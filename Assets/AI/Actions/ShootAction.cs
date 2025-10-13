using AI.Core;
using AI.Skills;
using UnityEngine;

namespace AI.Actions
{
    /// <summary>
    /// Shoots towards the player when within range and not on cooldown.
    /// </summary>
    [CreateAssetMenu(fileName = "ShootAction", menuName = "AI/Actions/Shoot")]
    public class ShootAction : ActionBase
    {
        private const float DefaultScore = 0.8f;

        [Tooltip("Skill asset executed when the action fires.")]
        [SerializeField] private ShootSkill shootSkill;

        public ShootSkill Skill => shootSkill;

        public override BossActionId ActionId => BossActionId.Shoot;

        public override bool Precheck(Blackboard blackboard)
        {
            if (shootSkill == null)
            {
                return false;
            }

            float distance = blackboard.Get(BlackboardKeys.DistToPlayer, float.PositiveInfinity);
            float cooldownTimer = blackboard.Get(BlackboardKeys.TimeSinceLastShot, shootSkill.Cooldown);
            return distance <= shootSkill.Range && cooldownTimer >= shootSkill.Cooldown;
        }

        public override float Score(Blackboard blackboard)
        {
            return DefaultScore;
        }

        public override void Execute(BossAIController controller, Blackboard blackboard, float deltaTime)
        {
            if (controller == null || shootSkill == null)
            {
                return;
            }

            controller.FacePlayer();

            if (shootSkill.TryExecute(controller, blackboard))
            {
                blackboard.Set(BlackboardKeys.TimeSinceLastShot, 0f);
            }
        }
    }
}
