using UnityEngine;
using System.Collections;
using Unity.Netcode;
using static UnityEngine.CullingGroup;
using System;

public class ReactorController : NetworkBehaviour, IStatusEffectApplier
{
    [Header("Component References")]
    [SerializeField] private SpaceshipController _spaceshipController;

    [Header("Runtime Data")]
    public ReactorRuntimeStats runtimeData;

    private readonly NetworkVariable<float> _networkTemperature = new(0f, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    private readonly NetworkVariable<ReactorState> _networkCurrentState = new(ReactorState.Stable, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    private readonly NetworkVariable<VentingStatus> _networkVentingStatus = new(VentingStatus.Idle, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    private readonly NetworkVariable<float> _networkLastHeatActionTime = new(0f, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    private readonly NetworkVariable<ReactorMaterialState> _networkMaterialState = new(ReactorMaterialState.Normal, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

    public event Action OnReactorInnitialization;

    public float Temperature => _networkTemperature.Value;
    public ReactorState CurrentState => _networkCurrentState.Value;
    public VentingStatus VentingStatus => _networkVentingStatus.Value;
    public bool CanPerformActions => (CurrentState == ReactorState.Stable || CurrentState == ReactorState.Warning) && VentingStatus != VentingStatus.ManualVenting;
    public bool HasReachedCriticalTemperature => Temperature >= runtimeData.criticalTemperature;
    public ReactorRuntimeStats RuntimeData => runtimeData;
    public float BaseMass => baseMass;
    public Rigidbody2D Rigidbody => _spaceshipController.rb;
    public SpaceshipController SpaceshipController => _spaceshipController;

    private ReactorBehaviorExecutor _behaviorExecutor;
    [SerializeField] private bool isInitialized = false;
    private float timeInCurrentState = 0f;
    private float baseMass;
    private Coroutine _manualVentingCoroutine;

    public override void OnNetworkSpawn()
    {
        _networkCurrentState.OnValueChanged += OnStateChangedClient;
        _networkTemperature.OnValueChanged += OnTemperatureChangedClient;
        _networkMaterialState.OnValueChanged += OnMaterialStateChanged;
        _networkVentingStatus.OnValueChanged += OnVentingStatusChanged;

        if (IsServer)
        {
            _networkTemperature.OnValueChanged += OnTemperatureChangedServer;
        }

        OnMaterialStateChanged(ReactorMaterialState.Normal, _networkMaterialState.Value);
    }

    public override void OnNetworkDespawn()
    {
        _networkCurrentState.OnValueChanged -= OnStateChangedClient;
        _networkTemperature.OnValueChanged -= OnTemperatureChangedClient;
        _networkMaterialState.OnValueChanged -= OnMaterialStateChanged;
        _networkVentingStatus.OnValueChanged -= OnVentingStatusChanged;

        if (IsServer)
        {
            _networkTemperature.OnValueChanged -= OnTemperatureChangedServer;
        }
    }

    private void Update()
    {
        if (!IsServer || !isInitialized || CurrentState == ReactorState.Meltdown) return;

        timeInCurrentState += Time.deltaTime;

        if (runtimeData.shutdownCooldownTimer > 0)
        {
            runtimeData.shutdownCooldownTimer -= Time.deltaTime;
        }

        if (runtimeData.manualVentCooldownTimer > 0)
        {
            runtimeData.manualVentCooldownTimer -= Time.deltaTime;
        }

        _behaviorExecutor?.ExecuteOnUpdate();

        HandleCooling();
        HandleStateTransitions();
    }

    public IEnumerator Initialize(SpaceshipController controller)
    {
        _spaceshipController = controller;
        Debug.Log($"Controller's local scale: {controller.gameObject.transform.localScale}");
        if (_spaceshipController.Data.reactor.baseReactor == null)
        {
            Debug.LogError($"FATAL: SpaceshipSO or Reactor Configuration is missing on {_spaceshipController.gameObject.name}", this);
            enabled = false;
            yield break;
        }

        runtimeData = new ReactorRuntimeStats(_spaceshipController.Data.reactor.baseReactor, _spaceshipController.Data.reactor);

        if (IsServer)
        {
            _behaviorExecutor = new ReactorBehaviorExecutor(this);
        }

        if (_spaceshipController.rb == null) Debug.LogError("Rigidbody2D not found on spaceship!");

        _spaceshipController.rb.useAutoMass = true;

        yield return new WaitForFixedUpdate();

        baseMass = _spaceshipController.rb.mass;
        Debug.Log($"Base mass initialized to: {baseMass}");

        isInitialized = true;

        OnMaterialStateChanged(_networkMaterialState.Value, _networkMaterialState.Value);

        OnReactorInnitialization?.Invoke();
    }
    private void OnVentingStatusChanged(VentingStatus previousStatus, VentingStatus newStatus)
    {
        if (IsServer && _behaviorExecutor != null)
        {
            _behaviorExecutor.ExecuteOnVentingStatusChanged(newStatus);
        }
    }
    private void OnStateChangedClient(ReactorState previousState, ReactorState newState)
    {
        Debug.Log($"CLIENT NOTIFIED: Reactor state changed to {newState}");
    }

    public void SetVentingStatus(VentingStatus newStatus)
    {
        if (IsServer)
        {
            _networkVentingStatus.Value = newStatus;
        }
    }

    private void SetState(ReactorState newState)
    {
        if (CurrentState == newState) return;

        if (IsServer)
        {
            ReactorState previousState = CurrentState;
            _networkCurrentState.Value = newState;
            timeInCurrentState = 0f;

            switch (previousState)
            {
                case ReactorState.Warning: _behaviorExecutor.ExecuteOnExitState(ReactorState.Warning); break;
            }

            switch (newState)
            {
                case ReactorState.Stable: _behaviorExecutor.ExecuteOnEnterState(ReactorState.Stable); break;
                case ReactorState.Warning: _behaviorExecutor.ExecuteOnEnterState(ReactorState.Warning); break;
                case ReactorState.Critical: _behaviorExecutor.ExecuteOnEnterState(ReactorState.Critical); break;
                case ReactorState.Shutdown: _behaviorExecutor.ExecuteOnEnterState(ReactorState.Shutdown); break;
                case ReactorState.Meltdown: _behaviorExecutor.ExecuteOnEnterState(ReactorState.Meltdown); break;
            }
        }
    }

    private void OnTemperatureChangedClient(float previousTemp, float newTemp) { }

    private void OnTemperatureChangedServer(float previousValue, float newValue)
    {
        _behaviorExecutor?.ExecuteOnTemperatureChanged();
    }

    public void AddHeatFromAction(ActionType actionType, bool isContinuous, float baseHeatAmount)
    {
        if (!IsServer || !CanPerformActions || HasReachedCriticalTemperature) return;

        float typeMultiplier = actionType switch
        {
            ActionType.Boost => runtimeData.boostHeatFactor,
            ActionType.Shield => runtimeData.shieldHeatFactor,
            ActionType.Weapon => runtimeData.weaponHeatFactor,
            ActionType.Ability => runtimeData.abilityHeatFactor,
            _ => 1f,
        };

        float finalHeat;

        if (runtimeData.reactorData.reactorType == ReactorType.CryoEngine)
        {
            if (typeMultiplier == 0) { finalHeat = 1; }
            else
            {
                finalHeat = ((baseHeatAmount / baseHeatAmount) + runtimeData.heatBonusPoint) * typeMultiplier;
            }

            if (_networkTemperature.Value < runtimeData.criticalTemperature - 1)
            {
                _networkTemperature.Value = Mathf.Max(0, Temperature + finalHeat);
                _networkLastHeatActionTime.Value = Time.time;
            }
            return;
        }

        finalHeat = (baseHeatAmount + runtimeData.heatBonusPoint) * typeMultiplier * runtimeData.heatGenerationRate;
        //Debug.Log($"{baseHeatAmount} + {runtimeData.heatBonusPoint} * {typeMultiplier} * {runtimeData.heatGenerationRate}");

        foreach (var behavior in runtimeData.reactorData.specialBehaviors)
        {
            if (behavior.heatScalesWithFill)
            {
                float tempNormalized = (runtimeData.maxTemperature > 0) ? Temperature / runtimeData.maxTemperature : 0;
                float scalingMultiplier = 1f + (tempNormalized * runtimeData.reactorData.heatScalingFactor);
                finalHeat *= scalingMultiplier;
            }
        }

        float heatToAdd = isContinuous ? finalHeat * Time.deltaTime : finalHeat;
        _networkTemperature.Value = Mathf.Max(0, Temperature + heatToAdd);
        _networkLastHeatActionTime.Value = Time.time;
    }

    [ServerRpc]
    public void StartManualVentingServerRpc()
    {
        if (!CanPerformActions || _manualVentingCoroutine != null || runtimeData.manualVentCooldownTimer > 0) return;

        if (runtimeData.reactorData.reactorType is ReactorType.ZeroPointEnergyEngine or ReactorType.SingularityEngine) return;

        foreach (var behavior in runtimeData.reactorData.specialBehaviors)
        {
            if (behavior.ventSpawnEffect)
            {
                _behaviorExecutor.SpawnEffect(behavior);
            }
        }

        _manualVentingCoroutine = StartCoroutine(ManualVentingSequence());
    }

    private IEnumerator ManualVentingSequence()
    {
        _networkTemperature.Value = Mathf.Max(0, Temperature - runtimeData.reactorData.manualVentHeatAmount);

        runtimeData.manualVentCooldownTimer = runtimeData.reactorData.manualVentCooldown;

        _networkVentingStatus.Value = VentingStatus.ManualVenting;

        yield return new WaitForSeconds(runtimeData.reactorData.manualVentDuration);

        if (_networkVentingStatus.Value == VentingStatus.ManualVenting)
        {
            _networkVentingStatus.Value = VentingStatus.Idle;
        }

        _manualVentingCoroutine = null;
    }

    [ServerRpc]
    public void StopManualVentingServerRpc()
    {
        if (VentingStatus == VentingStatus.ManualVenting)
        {
            if (_manualVentingCoroutine != null)
            {
                StopCoroutine(_manualVentingCoroutine);
                _manualVentingCoroutine = null;
            }
            _networkVentingStatus.Value = VentingStatus.Idle;
        }
    }

    [ServerRpc]
    public void ServerSetTemperaureServerRpc(float newTemperature)
    {
        if (!CanPerformActions || !IsServer) return;
        _networkTemperature.Value = Mathf.Max(0, newTemperature);
    }

    private void HandleCooling()
    {
        float coolingRate = 0f;

        switch (VentingStatus)
        {
            case VentingStatus.ManualVenting:
                coolingRate = runtimeData.manualVentRate;
                break;
            case VentingStatus.AutoVenting:
                coolingRate = runtimeData.shutdownCoolingRate;
                break;
            case VentingStatus.Idle:
                if (Time.time > _networkLastHeatActionTime.Value + runtimeData.passiveCoolingDelay)
                    coolingRate = CalculatePassiveCooling();
                break;
        }

        if (coolingRate > 0)
            _networkTemperature.Value = Mathf.Max(0, Temperature - (coolingRate * Time.deltaTime));
    }

    private float CalculatePassiveCooling()
    {
        float currentPassiveRate = runtimeData.passiveCoolingRate;
        float tempNormalized = (runtimeData.maxTemperature > 0) ? Temperature / runtimeData.maxTemperature : 0;

        foreach (var behavior in runtimeData.reactorData.specialBehaviors)
        {
            if (behavior.passiveCoolingSlowsWithFill && Temperature > 0)
            {
                float efficiency = 1f - tempNormalized;
                currentPassiveRate *= Mathf.Clamp01(efficiency);
            }
        }
        return currentPassiveRate;
    }

    private void HandleStateTransitions()
    {
        switch (CurrentState)
        {
            case ReactorState.Stable:
                if (Temperature >= runtimeData.maxTemperature)
                    SetState(ReactorState.Warning);
                break;

            case ReactorState.Warning:
                if (Temperature >= runtimeData.criticalTemperature)
                    SetState(ReactorState.Critical);
                else if (Temperature < runtimeData.maxTemperature)
                    SetState(ReactorState.Stable);
                else if (timeInCurrentState >= runtimeData.overheatDelay && runtimeData.shutdownCooldownTimer <= 0)
                {
                    SetState(ReactorState.Shutdown);
                    _spaceshipController.DisableAllSystems();
                }
                break;

            case ReactorState.Shutdown:
                _networkVentingStatus.Value = VentingStatus.AutoVenting;
                if (CanRecoverFromShutdown())
                {
                    runtimeData.shutdownCooldownTimer = runtimeData.reactorData.shutdownCooldown;
                    _spaceshipController.EnableAllSystems();
                    _networkVentingStatus.Value = VentingStatus.Idle;
                    SetState(Temperature >= runtimeData.maxTemperature ? ReactorState.Warning : ReactorState.Stable);
                }
                break;

            case ReactorState.Critical:
                if (timeInCurrentState >= runtimeData.criticalDelay)
                {
                    SetState(ReactorState.Meltdown);
                    HandleMeltdown();
                }
                break;
        }
    }

    private bool CanRecoverFromShutdown()
    {
        return runtimeData.reactorData.recoveryCondition switch
        {
            ShutdownRecoveryCondition.CooldownAndTimer => timeInCurrentState >= runtimeData.shutdownDelay && Temperature <= 0,
            ShutdownRecoveryCondition.TimerOnly => timeInCurrentState >= runtimeData.shutdownDelay,
            ShutdownRecoveryCondition.CooldownOnly => Temperature <= 0,
            _ => false,
        };
    }

    private void HandleMeltdown()
    {
        GameObject prefabToSpawn = runtimeData.reactorData.MeltdownEffect;
        if (prefabToSpawn == null)
        {
            Debug.Log($"{runtimeData.reactorData.reactorName} meltdown (no prefab). Ship destroyed!");
            _spaceshipController.SpaceShipDeathSequenceServerRpc(
                runtimeData.reactorData.meltdownDeathColor,
                runtimeData.reactorData.meltdownDeathMaterialIndex,
                false,
                0
            );
            return;
        }

        GameObject explosionInstance = Instantiate(prefabToSpawn, transform.position, Quaternion.identity);
        NetworkObject netObj = explosionInstance.GetComponent<NetworkObject>();

        var controller = explosionInstance.GetComponent<ExplosionController>();
        controller.Server_Initialize(
            _spaceshipController,
            runtimeData.reactorData.shipMiniturizesAfterDeath,
            runtimeData.reactorData.miniaturizationTime,
            runtimeData.reactorData.meltdownDeathColor,
            runtimeData.reactorData.meltdownDeathMaterialIndex
        );

        netObj.Spawn(true);

    }

    public void Server_SpawnPulseEffect(int behaviorIndex)
    {
        if (!IsServer) return;

        if (behaviorIndex < 0 || behaviorIndex >= runtimeData.reactorData.specialBehaviors.Count)
        {
            Debug.LogWarning($"Server_SpawnPulseEffect called with invalid index: {behaviorIndex}");
            return;
        }

        SpawnPulseEffectClientRpc(behaviorIndex);
    }

    [ClientRpc]
    private void SpawnPulseEffectClientRpc(int behaviorIndex)
    {
        if (behaviorIndex < 0 || behaviorIndex >= runtimeData.reactorData.specialBehaviors.Count)
        {
            Debug.LogWarning($"Client received SpawnPulseEffectClientRpc with invalid index: {behaviorIndex}");
            return;
        }

        ReactorBehaviorSO behavior = runtimeData.reactorData.specialBehaviors[behaviorIndex];

        if (behavior.effectPrefab != null)
        {
            Quaternion randomRot = Quaternion.Euler(0f, 0f, UnityEngine.Random.Range(0f, 360f));
            GameObject pulse = Instantiate(behavior.effectPrefab, transform.position, randomRot);

            if (pulse.TryGetComponent<AutoDestroy>(out var autoDestroy))
            {
                autoDestroy.Setup(
                    pulse.transform.localScale * behavior.pulseSizeMultiplier,
                    behavior.pulseDuration,
                    behavior.pulseGrowthTime,
                    behavior.pulseShrinkTime,
                    behavior.pulseSizeMultiplier,
                    behavior.pulseShrinkOnDestroy
                );
            }
        }
    }

    public void Server_SetMaterialState(ReactorMaterialState newState)
    {
        if (!IsServer) return;
        _networkMaterialState.Value = newState;
    }
    private void OnMaterialStateChanged(ReactorMaterialState previousState, ReactorMaterialState newState)
    {
        if (!isInitialized) return;

        var visuals = _spaceshipController.SpaceshipVisualsController;
        if (visuals == null || visuals.SpriteRenderer == null) return;

        Material materialToApply = _spaceshipController.Materials[0];

        Debug.Log($"State changed to {newState}. Default material is '{materialToApply.name}'.");

        var behaviorWithMaterials = runtimeData.reactorData.specialBehaviors.Find(b =>
            b.changeMaterialOnWarning || b.changeMaterialOnShutdown || b.changeMaterialOnCritical);

        if (behaviorWithMaterials != null)
        {
            switch (newState)
            {
                case ReactorMaterialState.Warning:
                    if (behaviorWithMaterials.changeMaterialOnWarning)
                        materialToApply = behaviorWithMaterials.warningMaterial;
                    break;
                case ReactorMaterialState.Shutdown:
                    if (behaviorWithMaterials.changeMaterialOnShutdown)
                        materialToApply = behaviorWithMaterials.shutdownMaterial;
                    break;
                case ReactorMaterialState.Critical:
                    if (behaviorWithMaterials.changeMaterialOnCritical)
                        materialToApply = behaviorWithMaterials.criticalMaterial;
                    break;
            }
        }

        if (materialToApply != null)
        {
            visuals.SpriteRenderer.material = materialToApply;
            Debug.Log($"Final material applied: '{materialToApply.name}'");
        }
    }

    public void ApplyEffect(SystemImpact impactedSystem, StatusEffects source) { throw new System.NotImplementedException(); }
    public void RemoveEffect(SystemImpact impactedSystem, StatusEffects source) { throw new System.NotImplementedException(); }
}