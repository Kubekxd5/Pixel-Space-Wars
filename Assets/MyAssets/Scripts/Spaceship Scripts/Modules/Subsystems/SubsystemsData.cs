using UnityEngine;

[System.Serializable]
public class SubsystemsData
{
    [Header("Radar")]
    public float sensorRange;       // km (radar)
    public float sensorResolution;  // Higher = more precise
    public float scanInterval;      // Seconds between scans

    [Header("Visual & Targeting")]
    public float viewRange;         // km (visual)
    public float targetingRange;    // km (combat)
    public float lockOnTime;        // Seconds to acquire lock.

    [Header("Stealth")]
    public float radarSignature;    // Lower = harder to detect
}
