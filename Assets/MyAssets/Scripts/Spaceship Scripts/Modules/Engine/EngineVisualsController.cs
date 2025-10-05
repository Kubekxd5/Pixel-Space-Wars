using System.Collections.Generic;
using UnityEngine;

public class EngineVisualsController : MonoBehaviour
{
    [Header("Main Thrusters")]
    [SerializeField] private float mainTrail_IdleLifetime = 0f;
    [SerializeField] private float mainTrail_ThrustLifetime = 1f;
    [SerializeField] private float mainTrail_BoostLifetime = 2f;


    [Header("Maneuvering Thrusters")]
    [SerializeField] private ParticleSystem maneuveringRightTrails;
    [SerializeField] private ParticleSystem maneuveringLeftTrails;

    #pragma warning disable
        [SerializeField] private bool isInitialized = false;
    #pragma warning restore

    public List<ManagedTrail> mainThrusters = new();
    public void Initialize(List<TrailRenderer> trails)
    {
        mainThrusters.Clear();

        if(trails == null) return;

        foreach (var trail in trails)
        {
            mainThrusters.Add(new ManagedTrail { trailRenderer = trail, baseLifetime = trail.time });
        }

        isInitialized = true;
    }

    public void UpdateVisuals(EngineState state)
    {
        if (!isInitialized) return;

        // 1. Handle Main Thruster Trails
        HandleMainThrusters(state);

        // 2. Handle Side/Turning Thrusters
        HandleTurningThrusters(state);
    }

    private void HandleMainThrusters(EngineState state)
    {
        foreach (var trail in mainThrusters)
        {
            float currentMultiplier = mainTrail_IdleLifetime;

            if (state.ForwardThrustNormalised > 0.1f)
            {
                currentMultiplier = mainTrail_ThrustLifetime;
            }
            if (state.IsBoosting)
            {
                currentMultiplier = mainTrail_BoostLifetime;
            }

            float targetLifetime = trail.baseLifetime * currentMultiplier;

            trail.trailRenderer.time = Mathf.Lerp(trail.trailRenderer.time, targetLifetime, Time.deltaTime * 10f);
        }
    }

    private void HandleTurningThrusters(EngineState state)
    {
        if (maneuveringLeftTrails == null || maneuveringRightTrails == null) return;

        // If turning right, fire the left thruster
        if (state.TurnTorqueNormalised > 0.1f)
        {
            if (!maneuveringLeftTrails.isPlaying) maneuveringLeftTrails.Play();
        }
        else
        {
            if (maneuveringLeftTrails.isPlaying) maneuveringLeftTrails.Stop();
        }

        // If turning left, fire the right thruster
        if (state.TurnTorqueNormalised < -0.1f)
        {
            if (!maneuveringRightTrails.isPlaying) maneuveringRightTrails.Play();
        }
        else
        {
            if (maneuveringRightTrails.isPlaying) maneuveringRightTrails.Stop();
        }
    }
}

public struct ManagedTrail
{
    public TrailRenderer trailRenderer;
    public float baseLifetime;
}
