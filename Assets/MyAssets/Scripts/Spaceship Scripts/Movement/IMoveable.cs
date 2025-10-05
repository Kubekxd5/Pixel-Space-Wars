using UnityEngine;

public interface IMoveable
{
    void HandleMovement(Vector2 moveInput, float turnInput, bool handbrakeInput, Rigidbody2D rb, EngineRuntimeData runtimeStats, float RTSStrength, bool toggleRTS);
}
