namespace AI.Core
{
    /// <summary>
    /// Centralised string keys for AI blackboard lookups.
    /// </summary>
    public static class BlackboardKeys
    {
        public const string DistToPlayer = "distToPlayer";
        public const string HpPercent = "hpPercent";
        public const string CurrentAction = "currentAction";
        public const string TimeSinceLastShot = "timeSinceLastShot";
        public const string SkillStates = "skillStates";
        public const string AnySkillActive = "anySkillActive";
        public const string Phase = "phase";
        public const string PhaseShiftReady = "phaseShiftReady";
    }
}
