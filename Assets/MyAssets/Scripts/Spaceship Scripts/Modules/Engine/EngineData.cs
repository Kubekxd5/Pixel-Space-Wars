using UnityEngine;

[System.Serializable]
public class EngineData
{
    [Header("Movement (km/h)")]
    [Range(0f, 300f)]
    public float acceleration;
    [Range(0f, 250f)]
    public float maxVelocity;
    [Range(0f, 250f)]
    public float minVelocity;
    [Range(0f, 250f)]
    public float handbrakeForce;
    [Range(1f, 5f)]
    public float handbrakeRampUpTime;
    [Range(1f, 5f)]
    public float maxHandbrakeMultiplier;

    [Header("Rotation")]
    [Range(0f, 20f)]
    public float maneuverability;
    [Range(0f, 150f)]
    public float maxAngularVelocity;
    [Range(0f, 20f)]
    public float angularDampening;


    [Header("Boost")]
    [Range(1f, 4f)]
    public float boostMultiplier;
    [Range(0f, 300)]
    public float boostHeatProduced;

    [Header("Trials")]
    public EngineTrials[] engineTrails;

    public void ClampByShipClass(ShipClass classType)
    {
        switch (classType)
        {
            case ShipClass.Corvette:
                acceleration = Mathf.Clamp(acceleration, 120f, 160f);
                maxVelocity = Mathf.Clamp(maxVelocity, 180f, 220f);
                minVelocity = Mathf.Clamp(minVelocity, 10f, 20f);
                handbrakeForce = Mathf.Clamp(handbrakeForce, 70f, 90f);
                maneuverability = Mathf.Clamp(maneuverability, 9f, 12f);
                maxAngularVelocity = Mathf.Clamp(maxAngularVelocity, 100f, 135f);
                angularDampening = Mathf.Clamp(angularDampening, 7f, 10f);

                handbrakeRampUpTime = Mathf.Clamp(handbrakeRampUpTime, 1f, 1.3f);
                maxHandbrakeMultiplier = Mathf.Clamp(maxHandbrakeMultiplier, 1.5f, 2f);
                boostMultiplier = Mathf.Clamp(boostMultiplier, 1f, 2f);
                boostHeatProduced = Mathf.Clamp(boostHeatProduced, 50f, 70f);
                break;

            case ShipClass.Frigate:
                acceleration = Mathf.Clamp(acceleration, 110f, 150f);
                maxVelocity = Mathf.Clamp(maxVelocity, 160f, 200f);
                minVelocity = Mathf.Clamp(minVelocity, 15f, 30f);
                handbrakeForce = Mathf.Clamp(handbrakeForce, 60f, 80f);
                maneuverability = Mathf.Clamp(maneuverability, 7f, 9f);
                maxAngularVelocity = Mathf.Clamp(maxAngularVelocity, 90f, 120f);
                angularDampening = Mathf.Clamp(angularDampening, 5f, 8f);

                handbrakeRampUpTime = Mathf.Clamp(handbrakeRampUpTime, 1.5f, 2f);
                maxHandbrakeMultiplier = Mathf.Clamp(maxHandbrakeMultiplier, 2.0f, 2.5f);
                boostMultiplier = Mathf.Clamp(boostMultiplier, 2.2f, 2.6f);
                boostHeatProduced = Mathf.Clamp(boostHeatProduced, 65f, 95f);
                break;

            case ShipClass.Destroyer:
                acceleration = Mathf.Clamp(acceleration, 100f, 140f);
                maxVelocity = Mathf.Clamp(maxVelocity, 145f, 180f);
                minVelocity = Mathf.Clamp(minVelocity, 20f, 35f);
                handbrakeForce = Mathf.Clamp(handbrakeForce, 50f, 70f);
                maneuverability = Mathf.Clamp(maneuverability, 5f, 7f);
                maxAngularVelocity = Mathf.Clamp(maxAngularVelocity, 75f, 100f);
                angularDampening = Mathf.Clamp(angularDampening, 4f, 7f);

                handbrakeRampUpTime = Mathf.Clamp(handbrakeRampUpTime, 2f, 2.5f);
                maxHandbrakeMultiplier = Mathf.Clamp(maxHandbrakeMultiplier, 2.5f, 3f);
                boostMultiplier = Mathf.Clamp(boostMultiplier, 2.0f, 2.3f);
                boostHeatProduced = Mathf.Clamp(boostHeatProduced, 85f, 140f);
                break;

            case ShipClass.Cruiser:
                acceleration = Mathf.Clamp(acceleration, 90f, 125f);
                maxVelocity = Mathf.Clamp(maxVelocity, 130f, 165f);
                minVelocity = Mathf.Clamp(minVelocity, 25f, 40f);
                handbrakeForce = Mathf.Clamp(handbrakeForce, 55f, 75f);
                maneuverability = Mathf.Clamp(maneuverability, 4f, 6f);
                maxAngularVelocity = Mathf.Clamp(maxAngularVelocity, 65f, 85f);
                angularDampening = Mathf.Clamp(angularDampening, 6f, 9f);

                handbrakeRampUpTime = Mathf.Clamp(handbrakeRampUpTime, 2.5f, 3.5f);
                maxHandbrakeMultiplier = Mathf.Clamp(maxHandbrakeMultiplier, 3.0f, 4.0f);
                boostMultiplier = Mathf.Clamp(boostMultiplier, 1.8f, 2.1f);
                boostHeatProduced = Mathf.Clamp(boostHeatProduced, 140f, 190f);
                break;

            case ShipClass.Capital:
                acceleration = Mathf.Clamp(acceleration, 80f, 115f);
                maxVelocity = Mathf.Clamp(maxVelocity, 120f, 150f);
                minVelocity = Mathf.Clamp(minVelocity, 20f, 35f);
                handbrakeForce = Mathf.Clamp(handbrakeForce, 65f, 85f);
                maneuverability = Mathf.Clamp(maneuverability, 3f, 5f);
                maxAngularVelocity = Mathf.Clamp(maxAngularVelocity, 55f, 75f);
                angularDampening = Mathf.Clamp(angularDampening, 7f, 10f);

                handbrakeRampUpTime = Mathf.Clamp(handbrakeRampUpTime, 3f, 5f);
                maxHandbrakeMultiplier = Mathf.Clamp(maxHandbrakeMultiplier, 3.5f, 5.0f);
                boostMultiplier = Mathf.Clamp(boostMultiplier, 1.6f, 1.9f);
                boostHeatProduced = Mathf.Clamp(boostHeatProduced, 190f, 280f);
                break;
        }
    }
}

[System.Serializable]
public struct EngineTrials
{
    public Vector3 trailLocation;
    public Material engineTrailMaterial;
    public GameObject engineTrailPrefab;
    public float engineTrailLifetime;
    public float engineTrailWidth;
    
    public EngineTrials(Vector3 loc, Material mat, GameObject trail, float life, float width)
    {
        trailLocation = loc;
        engineTrailMaterial = mat;
        engineTrailPrefab = trail;
        engineTrailLifetime = life;
        engineTrailWidth = width;
    }
}
