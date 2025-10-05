using UnityEngine;

/// <summary>
/// Defines the firing mechanism of a weapon, including its damage, fire rate,
/// resource consumption, and special properties like beam or hitscan behavior.
/// </summary>
[CreateAssetMenu(fileName = "New Weapon Core", menuName = "Game/Weapons/New Weapon Core")]
public class WeaponCoreSO : ScriptableObject
{
    public enum DamageType { Kinetic, Energy, Explosive }
    public enum FiringMode { SemiAuto, FullAuto, Burst, Charge }

    [Header("Core Weapon Info")]
    public string weaponName;
    [Tooltip("The prefab containing the weapon's sprite and muzzle point.")]
    public GameObject weaponVisualPrefab;
    [TextArea(3, 10)] public string weaponDescription;
    public MountSize requiredMountSize;

    [Header("Damage & Firing")]
    public DamageType damageType;
    [Tooltip("Base damage per shot or per second for beams.")]
    public float baseDamage;
    [Tooltip("Shots per second, or the delay between shots for SemiAuto.")]
    public float fireRate;
    [Tooltip("The projectile (ammo) this core fires.")]
    public ProjectileDataSO ammoType;

    [Header("Firing Mode")]
    public FiringMode firingMode;
    [Tooltip("For Burst mode: Number of shots in a single burst.")]
    public int burstShotCount = 3;
    [Tooltip("For Burst mode: Delay in seconds between each burst sequence.")]
    public float delayBetweenBursts = 0.5f;
    [Tooltip("For Charge mode: Time in seconds to reach full charge.")]
    public float chargeTime = 1.0f;
    [Tooltip("For Charge mode: Damage multiplier at full charge.")]
    public float fullChargeDamageMultiplier = 2.5f;

    [Header("Accuracy & Recoil")]
    [Tooltip("The base maximum angle of deviation from center when firing.")]
    public float spreadAngle = 2.0f;
    [Tooltip("How much spread is added per shot, simulating recoil.")]
    public float recoilPerShot = 0.5f;
    [Tooltip("How quickly the spread returns to its base value, in degrees per second.")]
    public float recoilRecoveryRate = 5.0f;

    [Header("Ship Resource Consumption")]
    [Tooltip("The base heat this weapon adds to the SHIP'S REACTOR per shot (or per second for beams).")]
    public float reactorHeatPerShot;

    [Header("Ammunition & Reload System")]
    [Tooltip("Shots fired before a reload is required. Set to 0 for weapons that don't use ammo.")]
    public int magazineSize = 0;
    [Tooltip("The time in seconds it takes to perform a full reload.")]
    public float reloadTime = 2.0f;

    [Header("Weapon Overheat System")]
    [Tooltip("The maximum heat a weapon can hold before it overheats. Set to 0 for weapons that don't use this mechanic.")]
    public float maxWeaponHeat = 0;
    [Tooltip("Heat added to THE WEAPON ITSELF per shot. Separate from reactor heat.")]
    public float weaponHeatPerShot;
    [Tooltip("Rate at which the weapon cools down per second when not firing.")]
    public float weaponCoolingRate;
    [Tooltip("How long the weapon is disabled in seconds after it overheats.")]
    public float overheatCooldownDuration;

    [Header("Special Properties")]
    [Tooltip("Is this an instantaneous hitscan weapon? Uses raycasting instead of a projectile.")]
    public bool isHitscan = false;
    [Tooltip("Is this a continuous beam weapon? Damage/costs are applied per second.")]
    public bool isBeamWeapon = false;
    [Tooltip("For shotgun-like weapons, how many projectiles are fired at once.")]
    public int projectileCount = 1;

    [Header("Audio & Visuals")]
    public GameObject muzzleFlashEffect;
    public AudioClip fireSound;
    public AudioClip chargeSound;
    public AudioClip overheatSound;
}
