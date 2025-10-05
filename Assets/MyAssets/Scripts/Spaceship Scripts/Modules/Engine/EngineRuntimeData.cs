using UnityEngine;

[System.Serializable]
public class EngineRuntimeData
{
    // Final Calculated Stat Variables
    public float acceleration;
    public float maxVelocity;
    public float minVelocity;
    public float handbrakeForce;
    public float maneuverability;
    public float maxAngularVelocity;
    public float angularDampening;
    public float handbrakeRampUpTime;
    public float maxHandbrakeMultiplier;
    public float boostMultiplier;

    // State Variables
    public float handbrakeHoldTime;
    public bool isOverheated;
    public bool isBoosting;
    public bool toggleRCS; // This determines if RCS is active at all

    [Header("RTS Configuration")]
    [Range(0.1f, 1f)]
    public float RCS_Strength;
    public float CurrentBoostMultiplier => isBoosting ? boostMultiplier : 1f;

    public EngineRuntimeData(EngineData baseEngineData)
    {
        acceleration = baseEngineData.acceleration;
        maxVelocity = baseEngineData.maxVelocity;
        minVelocity = baseEngineData.minVelocity;
        handbrakeForce = baseEngineData.handbrakeForce;
        maneuverability = baseEngineData.maneuverability;
        maxAngularVelocity = baseEngineData.maxAngularVelocity;
        angularDampening = baseEngineData.angularDampening;
        handbrakeRampUpTime = baseEngineData.handbrakeRampUpTime;
        maxHandbrakeMultiplier = baseEngineData.maxHandbrakeMultiplier;
        boostMultiplier = baseEngineData.boostMultiplier;
    }

    public void ClampVelocities(Rigidbody2D rb)
    {
        float boostedMax = maxVelocity * CurrentBoostMultiplier;
        float currentSpeed = rb.linearVelocity.magnitude;

        if (isBoosting)
        {
            if (currentSpeed > boostedMax)
            {
                rb.linearVelocity = Vector2.ClampMagnitude(rb.linearVelocity, boostedMax);
            }
        }
        else
        {
            if (currentSpeed > maxVelocity)
            {
                float newSpeed = Mathf.MoveTowards(currentSpeed, maxVelocity, angularDampening * Time.fixedDeltaTime);
                rb.linearVelocity = rb.linearVelocity.normalized * newSpeed;
            }
            else
            {
                rb.linearVelocity = Vector2.ClampMagnitude(rb.linearVelocity, maxVelocity);
            }
        }

        rb.angularVelocity = Mathf.Clamp(rb.angularVelocity, -maxAngularVelocity, maxAngularVelocity);
    }
}