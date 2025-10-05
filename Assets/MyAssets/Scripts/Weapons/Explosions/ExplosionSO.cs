using UnityEngine;

[CreateAssetMenu(fileName = "New Explosion", menuName = "Game/Effects/Explosion")]
public class ExplosionSO : ScriptableObject
{
    [Header("Explosion Visuals")]
    public GameObject explosionEffect;          // effect prefab to instantiate (with ExplosionController) 
    public GameObject explosionLeftovers;       // e.g., radiation cloud, debris

    [Header("Explosion Mechanics")]
    public ExplosionShapeType shapeType;
    public float explosionDamage;
    public float explosionForce;
    public float followDuration;
    public float followSpeed;

    [Header("Explosion Visuals")]
    public OnDestroyType shrinkExplosionOnDestroy;      // Should the explosion effect shrink when it expires?
    public float explosionDuration;                     // How long the explosion effect lasts
    public float explosionVisualScale;                  // Visual radius of the explosion
    public float explosionGrowthTime;                   // How quickly the explosion expands (for Explosion type)
    public float explosionDyingTime;                    // How quickly the explosion contracts (for Implosion type)
    public float explosionDissipateMutliplier;

    [Header("Leftover Visuals")]
    public OnDestroyType shrinkEffectOnDestroy;         // Should leftover effects shrink when they expire?
    public float effectDuration;                        // How long any leftover effects last (e.g., radiation)
    public float effectRadius;                          // Radius of any leftover effects
    public float effectGrowthTime;                      // How quickly leftover effects expand
    public float effectDyingTime;                       // How quickly leftover effects contract
    public float effectDissipateMutliplier;

    [Header("Shape Parameters")]
    [Tooltip("Used if Shape Type is Circle.")]
    public float explosionHitRadius;
    [Tooltip("Used if Shape Type is Box. Defines the width and height.")]
    public Vector2 boxDimensions;
    [Tooltip("Used if Shape Type is CustomPolygon. This MUST be a prefab with a PolygonCollider2D component on it.")]
    public GameObject polygonShapePrefab;

    [Header("Meltdown / Staged Sequence")]
    [Tooltip("If >1, triggers multiple explosion stages. Useful for reactor meltdowns.")]
    public int stages = 1;
    [Tooltip("Time between each explosion stage if stages > 1.")]
    public float stageInterval = 0.5f;
    [Tooltip("Multiplier for size and damage for each stage")]
    public float stageMultiplier = 1f;
    [Tooltip("Radius for within which to staged explosion sequence.")]
    public float stageRadius = 1f;
}

#region enums
/*public enum ExplosionType
{
    Explosion,   // Single point from the center that grows in size
    //Scatter,     // Multiple random points in an area
    None         // No effect (can be used for silent destruction)
}*/

public enum ExplosionShapeType
{
    Circle,
    Box,
    CustomPolygon // For using a specific PolygonCollider2D shape
}

public enum OnDestroyType
{
    Shrink,
    Dissipate
}
#endregion