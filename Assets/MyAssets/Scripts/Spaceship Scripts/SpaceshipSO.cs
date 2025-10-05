using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SpaceshipData", menuName = "Game/Spaceship/New Spaceship")]
public class SpaceshipSO : ScriptableObject
{
    [Header("Ship Identity")]
    public string shipName;
    [TextArea(3, 10)]
    public string shipDescription;

    [Header("Sprites")]
    public Sprite spaceshipSprite;      // Main body sprite for in-game
    public Sprite portraitSprite;       // UI selection screen icon

    [Header("Ship Blueprint Info")]
    public ShipClass shipClass;         // The physical hull class (size and potential)
    public ShipRole shipRole;           // The intended combat role (what it does)
    public ShipSilhouette shipRatio;    // The physical proportions (width/height ratio)

    [Header("Ship modules")]
    public HullData hull;                   // Health and armor - hit points and damage resistance
    public ShieldData shield;               // Shield system - durability and recharge
    public EngineData engine;               // Engine - thrust, boost, speed and maneuverability
    public ReactorConfiguration reactor;    // Reactor - heat management
    public SubsystemsData subsystems;       // Other subsystems - e.g. sensors, abilities, etc.

    [Header("Ship Weapons")]
    [Tooltip("The fixed, unchangeable hardpoints built into this ship's hull.")]
    public Hardpoint[] hardpoints;

    [Header("Exotic Features")]
    public Vector2 exoticScale = Vector2.one; // Custom scale for exotic ships

    [System.Serializable]
    public struct Hardpoint
    {
        [Tooltip("The name for this hardpoint (e.g., 'Spinal Cannon Mount', 'Port Turret').")]
        public string hardpointName;
        [Tooltip("The local position relative to the ship's root where this hardpoint will be created.")]
        public Vector3 mountPosition;
        [Tooltip("The local rotation of this hardpoint.")]
        public Vector3 mountRotation;

        [Header("Fixed Mount")]
        [Tooltip("The fixed, unchangeable mount that defines this hardpoint's properties.")]
        public WeaponMountDataSO typeOfMount;

        [Header("Hardpoint Overrides")]
        [Tooltip("Overrides the traverse speed from the mount data. Set to 0 to use the mount's default speed.")]
        public float overrideTraverseSpeed;
        [Tooltip("Overrides the firing arc from the mount data. Set to 0 to use the mount's default arc.")]
        public float overrideFiringArc;

        [Header("Default Equipment")]
        [Tooltip("Optional: The weapon core to equip in this slot on spawn. Leave null for an empty slot.")]
        public WeaponCoreSO defaultCore;
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (engine != null)
        {
            engine.ClampByShipClass(this.shipClass);
        }
    }
#endif

}

#region Enums
public enum ShipClass
    {
        Corvette,   // Smallest
        Frigate,    // Small
        Destroyer,  // Medium
        Cruiser,    // Large
        Capital,    // Largest
        Exotic      // Special
    }
    public enum ShipRole
    {
        Recon,          // Scout
        Assault,        // Pronolged combat
        Interceptor,    // Fast Assaults
        Siege,          // Heavy Assault
        Carrier,        // Supportive fire
        Freighter,      // Utility buff role
        Saboteur,       // Utility debuff role
        Exotic          // Utility special role
    }
    public enum ShipSilhouette
    {
        // --- Balanced Profiles ---
        Compact,
        Standard,
        Broad,

        // --- Length-Dominant Profiles ---
        Elongated,
        Javelin,

        // --- Width-Dominant Profiles ---
        Widebody,
        Massive,

        // --- Special Profiles ---
        Exotic
    }   
#endregion