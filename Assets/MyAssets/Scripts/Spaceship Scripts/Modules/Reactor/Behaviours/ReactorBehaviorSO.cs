using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "New Reactor Behavior", menuName = "Game/Reactor Behaviors/Configurable Behavior")]
public class ReactorBehaviorSO : ScriptableObject
{
    // --- GIMMICK-DEFINING BEHAVIORS ---
    // These booleans define the core "personality" or gimmick of the reactor.

    [Header("GIMMICK-DEFINING BEHAVIORS")]
    [Tooltip("Grants performance buffs when heat is in an optimal range (Geothermal gimmick).")]
    public bool hasOptimalHeatZone = false;

    [Tooltip("Reactor will deal continuous damage to its own hull while in Warning state (Symbiotic gimmick).")]
    public bool selfDamageInWarning = false;

    [Tooltip("Reactor rapidly cools when near enemy wreckage (Symbiotic gimmick).")]
    public bool leechesFromWreckage = false;

    [Tooltip("Reactor's mass increases as it enters the Warning state, peaking at Critical temp (Singularity gimmick).")]
    public bool massIncreasesInWarning = false;

    [Header("COOLING-BASED EFFECTS")]
    [Tooltip("If true, triggers a repeating effect while PASSIVE cooling is active.")]
    public bool effectOnPassiveCooling = false;
    [Tooltip("If true, triggers a one-shot effect when MANUAL venting begins.")]
    public bool effectOnManualVentStart = false;

    // --- STATE-BASED BEHAVIORS ---
    // These behaviors are triggered by specific reactor state changes or updates.

    [Header("STATE-BASED BEHAVIORS: ON UPDATE")]
    [Tooltip("Heat generation increases as the reactor gets hotter.")]
    public bool heatScalesWithFill = false;

    [Tooltip("Passive cooling becomes less effective as the reactor gets hotter.")]
    public bool passiveCoolingSlowsWithFill = false;


    [Header("STATE-BASED BEHAVIORS: ON STATE ENTER")]
    [Tooltip("When entering STABLE, instantly clears a percentage of the remaining heat.")]
    public bool clearResidualHeatOnStable = false;

    [Tooltip("When entering SHUTDOWN, instantly vents a flat amount of heat.")]
    public bool instantVentOnShutdown = false;

    [Tooltip("When entering SHUTDOWN, deals a burst of self-damage (Geothermal gimmick).")]
    public bool violentVentOnShutdown = false;

    [Tooltip("When entering SHUTDOWN, creates a periodic pulsing effect.")]
    public bool pulseEffectOnShutdown = false;

    [Tooltip("When entering CRITICAL, creates a periodic implosion/pulse effect.")]
    public bool implosionOnCritical = false;


    // --- BEHAVIOR DATA ---
    // Data fields used by the behaviors enabled above.

    [Header("DATA: Geothermal Buffs")]
    [Tooltip("The buff to apply when within the optimal heat zone.")]
    public StatusEffects geothermalBuff;
    [Range(0, 1)] public float optimalHeatMin = 0.5f;
    [Range(0, 1)] public float optimalHeatMax = 0.8f;

    [Header("DATA: Symbiotic Debuffs")]
    [Tooltip("The self-damage status effect to apply while in the Warning state.")]
    public StatusEffects symbioticDebuff;
    [Tooltip("The rate of self-damage per second for the Symbiotic behavior.")]
    public float selfDamageRate = 10f;
    [Tooltip("The amount of self-damage for the Violent Vent behavior.")]
    public float selfDamageOnViolentVent = 50f;

    [Tooltip("The amount of heat cleared by the Burst Vent.")]
    public bool ventSpawnEffect;
	
    // --- VISUAL BEHAVIORS ---
    [Header("STATE-BASED BEHAVIORS: VISUALS")]
    [Tooltip("Changes the ship's material upon entering the WARNING state.")]
    public bool changeMaterialOnWarning = false;
    [Tooltip("Changes the ship's material upon entering the SHUTDOWN state.")]
    public bool changeMaterialOnShutdown = false;
    [Tooltip("Changes the ship's material upon entering the CRITICAL state.")]
    public bool changeMaterialOnCritical = false;

    // --- MATERIAL CHANGE DATA ---
    [Header("DATA: Material Changes")]
    public Material warningMaterial;
    public Material shutdownMaterial;
    public Material criticalMaterial;

    [Header("DATA: Pulse & Implosion Effects")]
    public GameObject effectPrefab;
    [Tooltip("The interval in seconds between each pulse.")]
    public float pulseInterval = 1.0f;
    [Tooltip("The lifetime of a single pulse effect instance.")]
    public float pulseDuration = 2.0f;
    public float pulseSizeMultiplier = 1.5f;
    public float pulseGrowthTime = 0.2f;
    public float pulseShrinkTime = 0.3f;
    public OnDestroyType pulseShrinkOnDestroy = OnDestroyType.Shrink;


    [Header("DATA: Stable State Heat Clear")]
    [Range(0, 1)] public float stableHeatClearPercentage = 0.1f;
}