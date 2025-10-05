using UnityEngine;

public class SpaceMovementController : IMoveable
{
    public void HandleMovement(Vector2 moveInput, float turnInput, bool handbrakeInput, Rigidbody2D rb, EngineRuntimeData runtimeStats, float RTSStrength, bool toggleRTS)
    {
        // Movement
        if (moveInput.y != 0f)
        {
            rb.AddForce(runtimeStats.acceleration * 10 * runtimeStats.boostMultiplier * moveInput.y * Time.fixedDeltaTime * rb.gameObject.transform.up);
        }

        // Turning
        if (turnInput != 0f)
        {
            rb.AddTorque(-turnInput * runtimeStats.maneuverability * 100 * Time.fixedDeltaTime);
        }

        // Handbrake
        if (handbrakeInput)
        {
            runtimeStats.handbrakeHoldTime += Time.fixedDeltaTime;
            float brakeFactor = Mathf.Lerp(1f, runtimeStats.maxHandbrakeMultiplier, runtimeStats.handbrakeHoldTime / runtimeStats.handbrakeRampUpTime);

            rb.linearDamping = runtimeStats.handbrakeForce * 0.1f * brakeFactor;
            rb.angularDamping = runtimeStats.angularDampening * 0.1f * brakeFactor;
        }
        else
        {
            runtimeStats.handbrakeHoldTime = 0f;
            rb.linearDamping = 0f;
            rb.angularDamping = 0f;
        }

        // RTS Dampening (only when no input on that axis)
        if (toggleRTS && !handbrakeInput)
        {
            // Convert velocity to ship-local space
            Vector3 localVel = rb.gameObject.transform.InverseTransformDirection(rb.linearVelocity);

           /* // Only correct sideways if no horizontal movement input
            if (Mathf.Approximately(moveInput.x, 0f))
            {
                localVel.x = Mathf.MoveTowards(localVel.x, 0f, RTSStrength * runtimeStats.handbrakeForce * Time.fixedDeltaTime);
            }*/

            // Only correct forward/back if no vertical movement input
            if (Mathf.Approximately(moveInput.y, 0f))
            {
                localVel.y = Mathf.MoveTowards(localVel.y, 0f, RTSStrength * runtimeStats.handbrakeForce * 0.1f * Time.fixedDeltaTime);
            }

            rb.linearVelocity = rb.gameObject.transform.TransformDirection(localVel);

            // Only correct rotation if no turning input
            if (Mathf.Approximately(turnInput, 0f))
            {
                rb.angularVelocity = Mathf.MoveTowards(rb.angularVelocity, 0f, RTSStrength * runtimeStats.angularDampening * Time.fixedDeltaTime);
            }
        }

        // Clamp Velocities
        runtimeStats.ClampVelocities(rb);
    }
}