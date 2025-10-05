using UnityEngine;

[System.Serializable]
public class ReactorConfiguration
{
    [Header("Base Template")]
    [Tooltip("The base reactor ScriptableObject that this configuration modifies.")]
    public ReactorSO baseReactor;

    [Header("Ship-Specific Overrides")]
    [Tooltip("Check boxes and set new values here to override the stats from the base reactor.")]
    public ReactorOverrides overrides;

    // Capacity Getters
    public float GetMaxTemperature() => baseReactor ? baseReactor.maxTemperature * (overrides.overrideMaxTemperature ? overrides.maxTemperatureMultiplier : 1f) : 0f;
    public float GetCriticalTemperature() => baseReactor ? baseReactor.criticalTemperature * (overrides.overrideCriticalTemperature ? overrides.criticalTemperatureMultiplier : 1f) : 0f;

    // Heat Generation Getters
    public float GetHeatPointsPerAction() => baseReactor ? baseReactor.heatBonusPoint * (overrides.overrideHeatPointsPerAction ? overrides.heatPointsPerActionMultiplier : 1f) : 0f;
    public float GetHeatGenerationRate() => baseReactor ? baseReactor.heatGenerationRate * (overrides.overrideHeatGenerationRate ? overrides.heatGenerationRateMultiplier : 1f) : 1f;
    public float GetHeatScalingFactor() => baseReactor ? baseReactor.heatScalingFactor * (overrides.overrideHeatScalingFactor ? overrides.heatScalingFactorMultiplier : 1f) : 0f;

    // Cooling Getters
    public float GetPassiveCoolingRate() => baseReactor ? baseReactor.passiveCoolingRate * (overrides.overridePassiveCoolingRate ? overrides.passiveCoolingRateMultiplier : 1f) : 0f;
    public float GetPassiveCoolingDelay() => baseReactor ? baseReactor.passiveCoolingDelay * (overrides.overridePassiveCoolingDelay ? overrides.passiveCoolingDelayMultiplier : 1f) : 1f;
    public float GetManualVentRate() => baseReactor ? baseReactor.manualVentRate * (overrides.overrideManualVentRate ? overrides.manualVentRateMultiplier : 1f) : 0f;
    public float GetShutdownCoolingRate() => baseReactor ? baseReactor.shutdownCoolingRate * (overrides.overrideShutdownCoolingRate ? overrides.shutdownCoolingRateMultiplier : 1f) : 0f;
    public float GetShutdownHeatVentAmount() => baseReactor ? baseReactor.shutdownHeatVentAmount * (overrides.overrideShutdownHeatVentAmount ? overrides.shutdownHeatVentAmountMultiplier : 1f) : 0f;
    public float GetManualVentHeatAmount() => baseReactor ? baseReactor.manualVentHeatAmount * (overrides.overrideManualVentHeatVentAmount ? overrides.manualVentHeatVentAmount : 1f) : 0f;


    // State Transition Delay Getters
    public float GetOverheatDelay() => baseReactor ? baseReactor.overheatDelay * (overrides.overrideOverheatDelay ? overrides.overheatDelayMultiplier : 1f) : 1f;
    public float GetShutdownDelay() => baseReactor ? baseReactor.shutdownDelay * (overrides.overrideShutdownDelay ? overrides.shutdownDelayMultiplier : 1f) : 1f;
    public float GetCriticalDelay() => baseReactor ? baseReactor.criticalDelay * (overrides.overrideCriticalDelay ? overrides.criticalDelayMultiplier : 1f) : 1f;
    public float GetMeltdownDelay() => baseReactor ? baseReactor.meltdownDelay * (overrides.overrideMeltdownDelay ? overrides.meltdownDelayMultiplier : 1f) : 1f;

    // Action-Specific Heat Multiplier Getters
    public float GetBoostHeatMultiplier() => baseReactor ? baseReactor.typeModifiers.boostHeatMultiplier * (overrides.overrideBoostHeatMultiplier ? overrides.boostHeatMultiplier : 1f) : 1f;
    public float GetShieldHeatMultiplier() => baseReactor ? baseReactor.typeModifiers.shieldHeatMultiplier * (overrides.overrideShieldHeatMultiplier ? overrides.shieldHeatMultiplier : 1f) : 1f;
    public float GetWeaponHeatMultiplier() => baseReactor ? baseReactor.typeModifiers.weaponHeatMultiplier * (overrides.overrideWeaponHeatMultiplier ? overrides.weaponHeatMultiplier : 1f) : 1f;
    public float GetAbilityHeatMultiplier() => baseReactor ? baseReactor.typeModifiers.abilityHeatMultiplier * (overrides.overrideAbilityHeatMultiplier ? overrides.abilityHeatMultiplier : 1f) : 1f;
}

[System.Serializable]
public class ReactorOverrides
{
    [Header("--- Capacity Multipliers ---")]
    public bool overrideMaxTemperature;
    [Tooltip("e.g., 1.2 = 20% more, 0.8 = 20% less")] public float maxTemperatureMultiplier = 1f;

    public bool overrideCriticalTemperature;
    [Tooltip("e.g., 1.2 = 20% more, 0.8 = 20% less")] public float criticalTemperatureMultiplier = 1f;

    [Header("--- Heat Generation Multipliers ---")]
    public bool overrideHeatPointsPerAction;
    [Tooltip("e.g., 1.2 = 20% more, 0.8 = 20% less")] public float heatPointsPerActionMultiplier = 1f;

    public bool overrideHeatGenerationRate;
    [Tooltip("e.g., 1.2 = 20% more, 0.8 = 20% less")] public float heatGenerationRateMultiplier = 1f;

    public bool overrideHeatScalingFactor;
    [Tooltip("e.g., 1.2 = 20% more, 0.8 = 20% less")] public float heatScalingFactorMultiplier = 1f;

    [Header("--- Cooling Multipliers ---")]
    public bool overridePassiveCoolingRate;
    [Tooltip("e.g., 1.2 = 20% more, 0.8 = 20% less")] public float passiveCoolingRateMultiplier = 1f;

    public bool overridePassiveCoolingDelay;
    [Tooltip("e.g., 1.2 = 20% longer, 0.8 = 20% shorter")] public float passiveCoolingDelayMultiplier = 1f;

    public bool overrideManualVentRate;
    [Tooltip("e.g., 1.2 = 20% more, 0.8 = 20% less")] public float manualVentRateMultiplier = 1f;

    public bool overrideShutdownCoolingRate;
    [Tooltip("e.g., 1.2 = 20% more, 0.8 = 20% less")] public float shutdownCoolingRateMultiplier = 1f;

    public bool overrideShutdownHeatVentAmount;
    [Tooltip("e.g., 1.2 = 20% more, 0.8 = 20% less")] public float shutdownHeatVentAmountMultiplier = 1f;

    public bool overrideManualVentHeatVentAmount;
    [Tooltip("e.g., 1.2 = 20% more, 0.8 = 20% less")] public float manualVentHeatVentAmount = 1f;

    [Header("--- State Transition Delay Multipliers ---")]
    public bool overrideOverheatDelay;
    [Tooltip("e.g., 1.2 = 20% longer, 0.8 = 20% shorter")] public float overheatDelayMultiplier = 1f;

    public bool overrideShutdownDelay;
    [Tooltip("e.g., 1.2 = 20% longer, 0.8 = 20% shorter")] public float shutdownDelayMultiplier = 1f;

    public bool overrideCriticalDelay;
    [Tooltip("e.g., 1.2 = 20% longer, 0.8 = 20% shorter")] public float criticalDelayMultiplier = 1f;

    public bool overrideMeltdownDelay;
    [Tooltip("e.g., 1.2 = 20% longer, 0.8 = 20% shorter")] public float meltdownDelayMultiplier = 1f;

    [Header("--- Action-Specific Heat Multiplier Multipliers ---")]
    public bool overrideBoostHeatMultiplier;
    [Tooltip("e.g., 1.2 = 20% more, 0.8 = 20% less")] public float boostHeatMultiplier = 1f;

    public bool overrideShieldHeatMultiplier;
    [Tooltip("e.g., 1.2 = 20% more, 0.8 = 20% less")] public float shieldHeatMultiplier = 1f;

    public bool overrideWeaponHeatMultiplier;
    [Tooltip("e.g., 1.2 = 20% more, 0.8 = 20% less")] public float weaponHeatMultiplier = 1f;

    public bool overrideAbilityHeatMultiplier;
    [Tooltip("e.g., 1.2 = 20% more, 0.8 = 20% less")] public float abilityHeatMultiplier = 1f;
}

