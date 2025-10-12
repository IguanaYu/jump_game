using System;
using UnityEngine;

[CreateAssetMenu(fileName = "FlowLiteConfig", menuName = "Configs/Flow Lite Config")]
public class FlowLiteConfig : ScriptableObject
{
    [Header("Trigger Toggles")]
    public bool enableTimeTriggers = true;
    public bool enableHpTriggers = true;
    [Tooltip("When enabled, each milestone fires only once per fight run.")]
    public bool fireOnce = true;

    [Header("Milestones")]
    public int[] timeMilestonesSeconds = Array.Empty<int>();
    [Tooltip("Each value should be in the 0-1 range, representing remaining HP ratio.")]
    public float[] hpThresholds = Array.Empty<float>();
}
