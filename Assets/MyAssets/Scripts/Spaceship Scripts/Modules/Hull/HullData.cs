using UnityEngine;

[System.Serializable]
public class HullData
{
    [Header("Health & Integrity")]
    public float maxHullIntegrity;           // Total hull hitpoints
    public float currentHullIntegrity;

    [Header("Armor System")]
    public float armorDurability;            // Total armor durability (repairs possible mid-fight)
    public float maxArmorDurability;
    public float currentArmorDurability;

    public int armorRatingTier;             // Tier 1–5 vs Weapon Penetration
    public float armorAngle;                // Degrees, affects ricochet chance
    public float baseRicochetChance;        // 0–1 float
    public ArmorType armorType;
}

#region enums
    public enum ArmorType
    {
        Composite,    // Balanced vs all damage
        Plated,       // Strong vs kinetic, weak vs explosive
        Reactive,     // Strong vs explosive, weak vs kinetic
        Ablative,     // Strong vs energy, weak vs kinetic
        Crystaline    // Reflects energy, weak vs both kinetic/explosive
    }
#endregion
