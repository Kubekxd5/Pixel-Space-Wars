using UnityEngine;

[System.Serializable]
public class ReactorRuntimeStats
{
    // Effective Stats (Calculated at Initialization)

    [Header("Capacity")]
    public float maxTemperature;
    public float criticalTemperature;

    [Header("Heat Generation")]
    public float heatBonusPoint;
    public float heatGenerationRate;
    public float heatScalingFactor; // For Antimatter gimmick

    [Header("Cooling")]
    public float passiveCoolingRate;
    public float manualVentRate;
    public float shutdownCoolingRate;
    public float shutdownHeatVentAmount; // For Fusion gimmick

    [Header("State Timers")]
    public float passiveCoolingDelay;
    public float overheatDelay;
    public float shutdownDelay;
    public float criticalDelay;
    public float meltdownDelay;

    [Header("Action Heat Factors")]
    public float boostHeatFactor;
    public float shieldHeatFactor;
    public float weaponHeatFactor;
    public float abilityHeatFactor;

    // Runtime State (Changes during gameplay)

    [Header("Live State")]
    public float temperature;
    public float lastHeatActionTime;
    public float timeInStable;
    public float timeInWarning;
    public float timeInShutdown;
    public float timeInCritical;
    public float shutdownCooldownTimer;
    public float manualVentCooldownTimer;
    public ReactorState currentState = ReactorState.Stable;
    public VentingStatus ventingStatus = VentingStatus.Idle;
    public bool isOverloaded;
    public float overloadTimer;

    [Header("References")]
    public readonly ReactorSO reactorData;
    public readonly ReactorConfiguration config;

    // Constructor
    public ReactorRuntimeStats(ReactorSO baseReactor, ReactorConfiguration configuration = null)
    {
        reactorData = baseReactor;
        config = configuration ?? new ReactorConfiguration();

        ApplyConfiguration();
        CompleteReset();
    }

    public void ApplyConfiguration()
    {
        if (config == null || config.baseReactor == null)
        {
            Debug.LogError("Cannot apply configuration: ReactorConfiguration or its baseReactor is null!");
            return;
        }

        // Capacity
        heatBonusPoint = config.GetHeatPointsPerAction();
        maxTemperature = config.GetMaxTemperature();
        criticalTemperature = config.GetCriticalTemperature();

        // Heat Generation
        heatGenerationRate = config.GetHeatGenerationRate();
        heatScalingFactor = config.GetHeatScalingFactor();

        // Cooling
        passiveCoolingRate = config.GetPassiveCoolingRate();
        manualVentRate = config.GetManualVentRate();
        shutdownCoolingRate = config.GetShutdownCoolingRate();
        shutdownHeatVentAmount = config.GetShutdownHeatVentAmount();

        // State Timers
        passiveCoolingDelay = config.GetPassiveCoolingDelay();
        overheatDelay = config.GetOverheatDelay();
        shutdownDelay = config.GetShutdownDelay();
        criticalDelay = config.GetCriticalDelay();
        meltdownDelay = config.GetMeltdownDelay();

        boostHeatFactor = config.GetBoostHeatMultiplier();
        shieldHeatFactor = config.GetShieldHeatMultiplier();
        weaponHeatFactor = config.GetWeaponHeatMultiplier();
        abilityHeatFactor = config.GetAbilityHeatMultiplier();
    }

    public void CompleteReset()
    {
        currentState = ReactorState.Stable;
        temperature = 0f;

        timeInStable = 0f;
        timeInWarning = 0f;
        timeInShutdown = 0f;
        timeInCritical = 0f;
        shutdownCooldownTimer = 0f;

        overloadTimer = 0f;
        isOverloaded = false;
    }

    public void SetState(ReactorState newState)
    {
        if (currentState == newState) return;
        currentState = newState;
        timeInStable = 0f;
        timeInWarning = 0f;
        timeInShutdown = 0f;
        timeInCritical = 0f;
    }

    public void SetVentingStatus(VentingStatus newStatus)
    {
        if (ventingStatus == newStatus) return;
        ventingStatus = newStatus;
    }

    #region Temperature & Threshold Helpers

    // Returns the current heat level as a percentage (0.0 to 1.0+) of the max temperature.
    public float GetTemperatureNormalized()
    {
        if (maxTemperature <= 0) return 0f;
        return temperature / maxTemperature;
    }
    public bool IsAboveMaxTemperature()
    {
        return temperature >= maxTemperature;
    }
    public bool IsAtCriticalTemperature()
    {
        return temperature >= criticalTemperature;
    }

    #endregion

    #region Overload Helpers

    // A single method to manage the overload timer.
    public void UpdateOverloadTimer(float deltaTime)
    {
        if (isOverloaded)
        {
            overloadTimer -= deltaTime;
            if (overloadTimer <= 0)
            {
                isOverloaded = false;
                overloadTimer = 0;
            }
        }
    }
    public void TriggerOverload(float duration)
    {
        isOverloaded = true;
        overloadTimer = duration;
    }

    #endregion
}

#region enums
public enum ReactorState
{
    Stable,         // Below max temperature. Normal operation.
    Warning,        // Above max temperature, but below critical. Systems are still online but alarms are blaring.
    Shutdown,       // Emergency cooldown. Ship systems are disabled.
    Critical,       // Point of no return. Meltdown is imminent.
    Meltdown        // Kaboom.
}
public enum VentingStatus
{
    Idle,           // Not actively cooling beyond passive rate.
    ManualVenting,  // Player is holding the "vent" button.
    AutoVenting     // An automatic process, like emergency shutdown cooling.
}
public enum ReactorMaterialState
{
    Normal,
    Warning,
    Shutdown,
    Critical
}
#endregion