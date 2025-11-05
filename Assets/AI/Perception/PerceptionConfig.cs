using UnityEngine;

namespace AI.Perception
{
    /// <summary>
    /// ScriptableObject describing how perception sampling operates for a boss.
    /// </summary>
    [CreateAssetMenu(fileName = "PerceptionConfig", menuName = "AI/Perception Config")]
    public class PerceptionConfig : ScriptableObject
    {
        [Tooltip("Seconds between perception updates.")]
        [SerializeField, Min(0.01f)] private float updateInterval = 0.1f;
        [Tooltip("When enabled, distance checks ignore vertical offset and use absolute horizontal distance.")]
        [SerializeField] private bool useHorizontalDistance = true;
        [Tooltip("Layer mask used to auto-acquire the player if no transform is explicitly assigned.")]
        [SerializeField] private LayerMask playerMask = -1;
        [Tooltip("Radius used for optional player auto-acquire. Set to zero to disable.")]
        [SerializeField, Min(0f)] private float autoAcquireRadius = 30f;
        [Tooltip("HP ratio threshold that triggers phase two behaviour.")]
        [SerializeField, Range(0f, 1f)] private float phaseTwoThreshold = 0.5f;

        public float UpdateInterval => updateInterval;
        public bool UseHorizontalDistance => useHorizontalDistance;
        public LayerMask PlayerMask => playerMask;
        public float AutoAcquireRadius => autoAcquireRadius;
        public float PhaseTwoThreshold => phaseTwoThreshold;
    }
}
