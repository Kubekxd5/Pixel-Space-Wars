using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Defines the properties of the physical weapon mount or hardpoint.
/// This governs physical constraints and aiming capabilities.
/// </summary>
[CreateAssetMenu(fileName = "New Weapon Mount", menuName = "Game/Weapons/New Weapon Mount")]
public class WeaponMountDataSO : ScriptableObject
{
    [Header("Core Mount Info")]
    public string mountName;
    public MountSize size;
    [Tooltip("If true, this mount is an integral part of a ship's hull and cannot be swapped out.")]
    public bool isIntegral = false;

    [Header("Physical Properties")]
    [Tooltip("Mass added to the ship, affecting maneuverability.")]
    public float mass;

    [Header("Aiming & Targeting")]
    [Tooltip("How fast the turret rotates in degrees per second.")]
    public float traverseSpeed;
    [Tooltip("The total angle the mount can rotate, defining its firing arc. 360 means full rotation.")]
    [Range(0, 360)]
    public float firingArc = 360f;
    [Tooltip("The maximum range at which this mount's sensors can acquire a lock.")]
    public float sensorRange;
    [Tooltip("How the mount's rotation tracks the player's cursor.")]
    public CursorTrackType trackingType = CursorTrackType.Always;

    [Header("Resource Usage")]
    [Tooltip("Heat generated per second in the ship's reactor while the mount is actively traversing.")]
    public float traverseHeatGeneration = 0.5f;
}

#region enums
public enum MountSize { 
    Small = 1, 
    Medium = 2, 
    Large = 3, 
    Spinal = 4 
}
public enum CursorTrackType { 
    Always, 
    InFieldOfView, 
    None 
}
#endregion