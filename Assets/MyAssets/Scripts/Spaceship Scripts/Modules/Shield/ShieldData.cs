using UnityEngine;

[System.Serializable]
public class ShieldData
{
    [Header("Capacity")]
    public float maxShieldHP;
    public float currentShieldHP;

    [Header("Recharge")]
    public float rechargeRate;       // HP per second
    public float rechargeDelay;      // Seconds after damage before recharge starts

    [Header("Heat & Coverage")]
    public float heatFactor;         // 0–1, % of absorbed dmg converted into heat
    public ShieldCoverage coverage;
}

#region enum
    public enum ShieldCoverage
{
        None,          // No shields
        Surrounding,   // Full sphere
        FrontArc,      // Front arc only
        SideArc,       // Side shields
        Adaptive       // Dynamic coverage
    }
#endregion
