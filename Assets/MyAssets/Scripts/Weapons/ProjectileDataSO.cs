using UnityEngine;

/// <summary>
/// Defines the properties of a projectile, including its movement,
/// impact effects, and interactions with armor and point-defense systems.
/// </summary>
[CreateAssetMenu(fileName = "New Projectile", menuName = "Game/Weapons/New Projectile")]
public class ProjectileDataSO : ScriptableObject
{
    public enum ExplosionTriggerCondition
    {
        OnImpactOnly,
        OnImpactOrShotDown,
        OnAnyDestruction
    }

    [Header("Core Projectile Info")]
    public string projectileName;
    public GameObject projectilePrefab;

    [Header("Movement")]
    [Tooltip("The initial speed of the projectile when fired.")]
    public float muzzleVelocity;
    [Tooltip("How long the projectile exists in seconds before disappearing. Defines its max range.")]
    public float lifetime;
    [Tooltip("For missiles/torpedoes. Acceleration applied per second.")]
    public float thrust = 0f;

    [Header("Impact & Damage Application")]
    [Tooltip("A visual effect for non-explosive impacts (e.g., sparks).")]
    public GameObject impactEffectPrefab;
    [Tooltip("The ExplosionSO that defines the explosive payload. If null, the projectile does not explode.")]
    public ExplosionSO impactExplosion;
    [Tooltip("Defines the conditions under which the 'Impact Explosion' will be triggered.")]
    public ExplosionTriggerCondition explosionTrigger = ExplosionTriggerCondition.OnImpactOnly;
    [Tooltip("A multiplier applied ONLY to the direct-hit damage from the Weapon Core. Does not affect explosion damage.")]
    public float damageMultiplier = 1.0f;

    [Header("Armor Interaction Properties")]
    [Tooltip("The piercing tier of this projectile. Compared directly against the target's Armor Tier to determine damage reduction.")]
    [Range(1, 5)]
    public int armorPiercingTier = 1;
    [Tooltip("For Kinetic damage: Ignores a percentage of the target's ricochet rating. Counters Plated armor.")]
    [Range(0f, 1f)]
    public float impactNormalization = 0f;
    [Tooltip("Percentage of damage that bypasses armor and is applied directly to the hull.")]
    [Range(0f, 1f)]
    public float bleedthroughModifier = 0f;

    [Header("Durability & Point-Defense")]
    [Tooltip("If true, this projectile can be targeted and damaged by other weapons.")]
    public bool canBeShotDown = false;
    [Tooltip("The damage the projectile can sustain before being destroyed. Only used if 'Can Be Shot Down' is true.")]
    public int health = 1;

    [Header("Homing/Tracking Properties")]
    [Tooltip("How sharply the projectile can turn to chase a target, in degrees per second.")]
    public float homingStrength = 0f;
    [Tooltip("Delay in seconds after firing before homing activates.")]
    public float lockOnDelay = 0.5f;

    [Header("Chaining Properties")]
    [Tooltip("The maximum number of times the projectile can jump to a new target.")]
    public int maxChainBounces = 0;
    [Tooltip("The radius it will search for a new target to chain to.")]
    public float chainSeekRadius = 10f;
    [Tooltip("The percentage of damage lost per bounce. 0.30 = 30% less damage each jump.")]
    public float damageFalloffPerBounce = 0.30f;
}