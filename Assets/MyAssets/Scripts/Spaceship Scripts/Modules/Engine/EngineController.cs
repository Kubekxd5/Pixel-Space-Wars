using Unity.Netcode;
using UnityEngine;

public class EngineController : MonoBehaviour, IStatusEffectApplier
{
    private EngineRuntimeData runtimeStats;
    private Rigidbody2D rb;
    private ReactorController reactorController;

    private SpaceshipController spaceshipController;
    public EngineRuntimeData RuntimeStats => runtimeStats;

    [Header("Visuals")]
    [SerializeField] private EngineVisualsController visualsController;
    public bool IsOperational => spaceshipController != null && spaceshipController.IsEngineOperational.Value;

    [Header("Movement Controllers")]
    private readonly IMoveable spaceMovementController = new SpaceMovementController();
    private readonly IMoveable atmosphereMovementController = new AtmosphereMovementController();

    [SerializeField] public bool IsInAtmosphere = false;
    [SerializeField] private bool isInitialized = false;

    public void Initialize(SpaceshipController controller)
    {
        this.spaceshipController = controller;
        this.reactorController = controller.ReactorController;

        rb = controller.GetComponent<Rigidbody2D>();

        runtimeStats = new EngineRuntimeData(spaceshipController.Data.engine);

        RoleModifierSO roleModifier = spaceshipController.Role;
        if (roleModifier != null)
        {
            roleModifier.ApplyToEngine(runtimeStats);
        }

        ApplyUnitConversions();

        ApplyEnvironmentModifiers();

        visualsController = controller.EngineVisualsController;

        isInitialized = true;
    }

    public void ApplyMovement(Vector2 moveInput, float turnInput, bool handbrakeInput, bool isBoosting, bool RCSEnabled)
    {
        if (!isInitialized) return;

        if (!IsOperational)
        {
            EngineState off = new()
            {
                ForwardThrustNormalised = 0f,
                TurnTorqueNormalised = 0f,
                IsBoosting = false
            };
            visualsController.UpdateVisuals(off);
            return;
        }
        // 1. Update boosting state
        runtimeStats.toggleRCS = RCSEnabled;
        runtimeStats.isBoosting = isBoosting && reactorController.CanPerformActions;

        // 2. Handle heat generation to reactor
        if (runtimeStats.isBoosting)
        {
            reactorController.AddHeatFromAction(ActionType.Boost, true, spaceshipController.Data.engine.boostHeatProduced);
        }

        // 3. Prepare engine visuals
        EngineState currentState = new()
        {
            ForwardThrustNormalised = Mathf.Clamp01(moveInput.y),
            TurnTorqueNormalised = turnInput,
            IsBoosting = runtimeStats.isBoosting
        };

        if (visualsController != null)
        {
            visualsController.UpdateVisuals(currentState);
        }

        // 4. Delegate to the correct movement controller
        IMoveable currentMovement = IsInAtmosphere ? atmosphereMovementController : spaceMovementController;
        currentMovement.HandleMovement(moveInput, turnInput, handbrakeInput, rb, runtimeStats, runtimeStats.RCS_Strength, runtimeStats.toggleRCS);
    }

    void IStatusEffectApplier.ApplyEffect(SystemImpact impactedSystem, StatusEffects source)
    {
        switch (impactedSystem.fieldName)
        {
            case "acceleration":
                runtimeStats.acceleration *= impactedSystem.magnitude;
                Debug.Log("Applied acceleration effect: " + impactedSystem.magnitude);
                Debug.Log("New acceleration: " + runtimeStats.acceleration);
                break;
            case "maxVelocity":
                runtimeStats.maxVelocity *= impactedSystem.magnitude;
                Debug.Log("Applied maxVelocity effect: " + impactedSystem.magnitude);
                Debug.Log("New maxVelocity: " + runtimeStats.maxVelocity);
                break;
            case "maneuverability":
                runtimeStats.maneuverability *= impactedSystem.magnitude;
                break;
            case "maxAngularVelocity":
                runtimeStats.maxAngularVelocity *= impactedSystem.magnitude;
                break;
            case "angularDampening":
                runtimeStats.angularDampening *= impactedSystem.magnitude;
                break;
            case "boostMultiplier":
                runtimeStats.boostMultiplier *= impactedSystem.magnitude;
                break;
            default:
                Debug.LogWarning("Unknown field name in SystemImpact: " + impactedSystem.fieldName);
                break;
        }
    }

    void IStatusEffectApplier.RemoveEffect(SystemImpact impactedSystem, StatusEffects source)
    {
        switch (impactedSystem.fieldName)
        {
            case "acceleration":
                runtimeStats.acceleration /= impactedSystem.magnitude;
                break;
            case "maxVelocity":
                runtimeStats.maxVelocity /= impactedSystem.magnitude;
                break;
            case "maneuverability":
                runtimeStats.maneuverability /= impactedSystem.magnitude;
                break;
            case "maxAngularVelocity":
                runtimeStats.maxAngularVelocity /= impactedSystem.magnitude;
                break;
            case "angularDampening":
                runtimeStats.angularDampening /= impactedSystem.magnitude;
                break;
            case "boostMultiplier":
                runtimeStats.boostMultiplier /= impactedSystem.magnitude;
                break;
            default:
                Debug.LogWarning("Unknown field name in SystemImpact: " + impactedSystem.fieldName);
                break;
        }
    }

    private void ApplyEnvironmentModifiers()
    {
        if (!IsInAtmosphere)
        {
            runtimeStats.maxVelocity *= 0.5f;
            runtimeStats.handbrakeForce *= 0.25f;
            runtimeStats.maxAngularVelocity *= 1f;
            runtimeStats.maneuverability *= 30f;
            runtimeStats.angularDampening *= 5f;
        }
        else
        {
            runtimeStats.maxVelocity *= 1f;
            runtimeStats.handbrakeForce *= 1f;
            runtimeStats.maxAngularVelocity *= 2f;
            runtimeStats.maneuverability *= 20f;
            runtimeStats.angularDampening *= 25f;
        }
    }
    private void ApplyUnitConversions()
    {
        runtimeStats.acceleration = (runtimeStats.acceleration / 3.6f) * 10f;
        runtimeStats.maxVelocity /= 3.6f;
        runtimeStats.minVelocity /= 3.6f;
    }

}


#region struct
public struct EngineState
{
    public float ForwardThrustNormalised;
    public float TurnTorqueNormalised;
    public bool IsBoosting;
}
#endregion