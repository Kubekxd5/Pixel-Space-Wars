using UnityEngine;

public class AtmosphereMovementController : IMoveable
{
    public void HandleMovement(Vector2 moveInput, float turnInput, bool handbrakeInput, Rigidbody2D rb, EngineRuntimeData runtimeStats, float RTSStrength, bool toggleRTS)
    {
        // Turning (Direct Torque Application)
        if (Mathf.Abs(turnInput) > 0.01f)
        {
            // Apply torque smoothly with acceleration curve
            float targetTorque = -turnInput * runtimeStats.maneuverability * 100f;
            rb.AddTorque(targetTorque * Time.fixedDeltaTime);
        }
        else
        {
            // Smooth angular drag instead of instant snap
            float smoothDamp = runtimeStats.angularDampening * 500f;
            rb.angularVelocity = Mathf.MoveTowards(rb.angularVelocity, 0f, smoothDamp * Time.fixedDeltaTime);
        }


        float currentSpeed;

        // Movement (Forced Forward)
        if (moveInput.y != 0 && rb.linearVelocity.magnitude >= runtimeStats.minVelocity)
        {
            rb.AddForce(runtimeStats.acceleration * 10 * runtimeStats.CurrentBoostMultiplier * moveInput.y * Time.fixedDeltaTime * rb.gameObject.transform.up);
        }

        // Maintain Minimum Speed when no input
        if (moveInput.y == 0 && rb.linearVelocity.magnitude < runtimeStats.minVelocity)
        {
            currentSpeed = runtimeStats.minVelocity;
        }
        else
        {
            currentSpeed = rb.linearVelocity.magnitude;
        }

        rb.linearVelocity = rb.gameObject.transform.up * currentSpeed;

        // Min/Max Speed Clamping
        if (rb.linearVelocity.magnitude < runtimeStats.minVelocity && moveInput.y > 0)
        {
            rb.linearVelocity = rb.gameObject.transform.up * runtimeStats.minVelocity;
        }
        runtimeStats.ClampVelocities(rb);

        // Handbrake (Direct Velocity Reduction)
        if (handbrakeInput)
        {
            Vector2 minVector = rb.gameObject.transform.up * runtimeStats.minVelocity;
            rb.linearVelocity = Vector2.MoveTowards(rb.linearVelocity, minVector, runtimeStats.handbrakeForce * Time.fixedDeltaTime);
        }
    }
}