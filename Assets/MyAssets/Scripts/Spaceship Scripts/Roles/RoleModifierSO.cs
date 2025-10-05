using System.Net.Security;
using UnityEngine;

[CreateAssetMenu(fileName = "New Role", menuName = "Game/Spaceship/New Role")]
public class RoleModifierSO : ScriptableObject
{
    [Header("Subsystem Modifiers")]
    public EngineModifiers engineModifiers;
    /*public HullModifiers hullModifiers;
    public ShieldModifiers shieldModifiers;
    public ReactorModifiers reactorModifiers;
    */
    public void ApplyToEngine(EngineRuntimeData runtimeStats)
    {
        engineModifiers.Apply(runtimeStats);
    }
    /*public void ApplyToHull(HullRuntimeStats runtimeStats, HullData baseData)
    {
        hullModifiers.Apply(runtimeStats, baseData);
    }

    public void ApplyToShield(ShieldRuntimeStats runtimeStats, ShieldData baseData)
    {
        shieldModifiers.Apply(runtimeStats, baseData);
    }

    public void ApplyToReactor(ReactorRuntimeStats runtimeStats, ReactorData baseData)
    {
        reactorModifiers.Apply(runtimeStats, baseData);
    }*/
}

[System.Serializable]
public struct EngineModifiers : IRoleModifier<EngineRuntimeData>
{
    public float accelerationMod;
    public float maxVelocityMod;
    public float minVelocityMod;
    public float handbrakeForceMod;
    public float maneuverabilityMod;
    public float maxAngularVelocityMod;
    public float angularDampeningMod;
    public float handbrakeRampUpTimeMod;
    public float maxHandbrakeMultiplierMod;
    public float boostMultiplierMod;

    public EngineModifiers(float standard)
    {
        standard = 1f;
        accelerationMod = standard;
        maxVelocityMod = standard;
        minVelocityMod = standard;
        handbrakeForceMod = standard;
        maneuverabilityMod = standard;
        maxAngularVelocityMod = standard;
        angularDampeningMod = standard;
        handbrakeRampUpTimeMod = standard;
        maxHandbrakeMultiplierMod = standard;
        boostMultiplierMod = standard;
    }
    public void Apply(EngineRuntimeData runtimeStats)
    {
        runtimeStats.acceleration *= accelerationMod;
        runtimeStats.maxVelocity *= maxVelocityMod;
        runtimeStats.minVelocity *= minVelocityMod;
        runtimeStats.handbrakeForce *= handbrakeForceMod;
        runtimeStats.maneuverability *= maneuverabilityMod;
        runtimeStats.maxAngularVelocity *= maxAngularVelocityMod;
        runtimeStats.angularDampening *= angularDampeningMod;
        runtimeStats.handbrakeRampUpTime *= handbrakeRampUpTimeMod;
        runtimeStats.maxHandbrakeMultiplier *= maxHandbrakeMultiplierMod;
        runtimeStats.boostMultiplier *= boostMultiplierMod;
    }
}
