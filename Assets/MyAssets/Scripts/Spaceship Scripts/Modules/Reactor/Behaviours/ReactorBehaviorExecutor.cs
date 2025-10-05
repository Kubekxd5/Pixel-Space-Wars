using UnityEngine;
using System.Collections;
using System;

public class ReactorBehaviorExecutor
{
    private readonly ReactorController _controller;
    private readonly ReactorRuntimeStats _runtimeData;
    private Coroutine _activeStateCoroutine;
    private float _manualVentCooldownTimer;

    public ReactorBehaviorExecutor(ReactorController controller)
    {
        _controller = controller;
        _runtimeData = controller.RuntimeData;
    }

    // --- Main Update Loop ---
    public void ExecuteOnUpdate()
    {
        if (_manualVentCooldownTimer > 0)
        {
            _manualVentCooldownTimer -= Time.deltaTime;
        }

        foreach (var behavior in _runtimeData.reactorData.specialBehaviors)
        {
            if (_controller.CurrentState == ReactorState.Warning)
            {
                if (behavior.massIncreasesInWarning) UpdateSingularityMass();
                if (behavior.selfDamageInWarning) HandleSymbioticSelfDamage(behavior);
            }
            if (behavior.hasOptimalHeatZone) HandleGeothermalBuffs(behavior);
        }
    }

    // --- State & Status Change Entry Points ---
    public void ExecuteOnEnterState(ReactorState newState)
    {
        if (_activeStateCoroutine != null)
        {
            _controller.StopCoroutine(_activeStateCoroutine);
            _activeStateCoroutine = null;
        }

        switch (newState)
        {
            case ReactorState.Stable: OnEnterStable(); break;
            case ReactorState.Warning: OnEnterWarning(); break;
            case ReactorState.Shutdown: OnEnterShutdown(); break;
            case ReactorState.Critical: OnEnterCritical(); break;
            case ReactorState.Meltdown: OnEnterMeltdown(); break;
        }
    }
    public void ExecuteOnTemperatureChanged()
    {
        foreach (var behavior in _runtimeData.reactorData.specialBehaviors)
        {
            // --- This is where the continuous logic now lives ---
            if (_controller.CurrentState == ReactorState.Warning && behavior.massIncreasesInWarning)
            {
                UpdateSingularityMass();
            }
            else if (behavior.massIncreasesInWarning) // Reset if not in warning
            {
                ResetSingularityMass();
            }

            if (behavior.hasOptimalHeatZone)
            {
                HandleGeothermalBuffs(behavior);
            }
        }
    }
    public void ExecuteOnExitState(ReactorState oldState)
    {
        switch (oldState)
        {
            case ReactorState.Warning: OnExitWarning(); break;
        }
    }

    public void ExecuteOnVentingStatusChanged(VentingStatus newStatus)
    {
        foreach (var behavior in _runtimeData.reactorData.specialBehaviors)
        {
            if (behavior.effectOnManualVentStart && newStatus == VentingStatus.ManualVenting)
            {
                if (_manualVentCooldownTimer <= 0)
                {
                    if(behavior.ventSpawnEffect) SpawnEffect(behavior);
                }
                return;
            }
            if (behavior.effectOnPassiveCooling && newStatus == VentingStatus.AutoVenting)
            {
                if (_manualVentCooldownTimer <= 0)
                {
                    if (behavior.ventSpawnEffect) SpawnEffect(behavior);
                }
                return;
            }
        }
        _controller.SetVentingStatus(newStatus);
    }

    // --- Private State Logic Methods ---
    private void OnEnterStable()
    {
        _controller.Server_SetMaterialState(ReactorMaterialState.Normal);
        foreach (var behavior in _runtimeData.reactorData.specialBehaviors)
        {
            if (behavior.clearResidualHeatOnStable)
            {
                _controller.ServerSetTemperaureServerRpc(_controller.Temperature * (1f - behavior.stableHeatClearPercentage));
            }
        }
    }

    private void OnEnterWarning()
    {
        _controller.Server_SetMaterialState(ReactorMaterialState.Warning);
        foreach (var behavior in _runtimeData.reactorData.specialBehaviors)
        {
            if (behavior.massIncreasesInWarning)
            {
                _controller.Rigidbody.useAutoMass = false;
            }
        }
    }

    private void OnExitWarning()
    {
        foreach (var behavior in _runtimeData.reactorData.specialBehaviors)
        {
            if (behavior.massIncreasesInWarning)
            {
                ResetSingularityMass();
            }
            if (behavior.selfDamageInWarning && behavior.symbioticDebuff != null)
            {
                _controller.SpaceshipController.RemoveStatusEffect(behavior.symbioticDebuff);
            }
        }
    }

    private void OnEnterShutdown()
    {
        _controller.Server_SetMaterialState(ReactorMaterialState.Shutdown);
        foreach (var behavior in _runtimeData.reactorData.specialBehaviors)
        {
            if (behavior.instantVentOnShutdown)
            {
                _controller.ServerSetTemperaureServerRpc(_controller.Temperature - _runtimeData.shutdownHeatVentAmount);
            }
            if (behavior.pulseEffectOnShutdown)
            {
                _activeStateCoroutine = _controller.StartCoroutine(PulseCoroutine(behavior, ReactorState.Shutdown));
            }
            if (behavior.violentVentOnShutdown)
            {
                // TODO: Apply self-damage & spawn networked explosion
            }
        }
    }

    private void OnEnterCritical()
    {
        _controller.Server_SetMaterialState(ReactorMaterialState.Critical);
        foreach (var behavior in _runtimeData.reactorData.specialBehaviors)
        {
            if (behavior.implosionOnCritical)
            {
                SpawnEffect(behavior);
            }
        }
    }

    private void OnEnterMeltdown() { }

    // --- Private Helper Methods ---
    private void HandleGeothermalBuffs(ReactorBehaviorSO behavior)
    {
        float heatPercent = _runtimeData.GetTemperatureNormalized();
        bool inZone = heatPercent >= behavior.optimalHeatMin && heatPercent <= behavior.optimalHeatMax;
        bool hasBuff = _controller.SpaceshipController.activeStatusEffects.Contains(behavior.geothermalBuff);

        if (inZone && !hasBuff)
            _controller.SpaceshipController.ApplyStatusEffect(behavior.geothermalBuff);
        else if (!inZone && hasBuff)
            _controller.SpaceshipController.RemoveStatusEffect(behavior.geothermalBuff);
    }

    public void HandleSymbioticSelfDamage(ReactorBehaviorSO behavior)
    {
        if (behavior.symbioticDebuff == null) return;
        bool hasDebuff = _controller.SpaceshipController.activeStatusEffects.Contains(behavior.symbioticDebuff);
        if (!hasDebuff)
        {
            _controller.SpaceshipController.ApplyStatusEffect(behavior.symbioticDebuff);
        }
    }

    public void UpdateSingularityMass()
    {
        float warningRange = _runtimeData.criticalTemperature - _runtimeData.maxTemperature;
        if (warningRange <= 0) return;

        float warningPercent = (_controller.Temperature - _runtimeData.maxTemperature) / warningRange;
        _controller.Rigidbody.mass = _controller.BaseMass * (1 + Mathf.Clamp01(warningPercent));
    }

    public void ResetSingularityMass()
    {
        if (!_controller.Rigidbody.useAutoMass)
        {
            _controller.Rigidbody.useAutoMass = true;
        }
    }

    public void SpawnEffect(ReactorBehaviorSO behavior)
    {
        int behaviorIndex = _runtimeData.reactorData.specialBehaviors.IndexOf(behavior);
        if (behaviorIndex != -1)
        {
            _controller.Server_SpawnPulseEffect(behaviorIndex);
        }
    }

    private IEnumerator PulseCoroutine(ReactorBehaviorSO behavior, ReactorState activeState)
    {
        while (_controller.CurrentState == activeState)
        {
            SpawnEffect(behavior);
            yield return new WaitForSeconds(behavior.pulseInterval);
        }
        _activeStateCoroutine = null;
    }
}