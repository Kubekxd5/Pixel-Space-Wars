using System;
using UnityEngine;

[CreateAssetMenu(fileName = "New Status Effect", menuName = "Game/StatusEffect")]
public class StatusEffects : ScriptableObject
{
    [Header("Status Identity")]
    public string statusName;
    public Sprite statusIcon;

    [Header("Status Times")]
    public float effectDuration;            // Duration in seconds (0 = permanent)
    public float effectInterval;            // Interval in seconds for periodic effects (0 = constant)

    [Header("Systems to impact")]
    public StatusType statusType;             // Buff or Debuff
    public SystemImpact[] impactedSystem = Array.Empty<SystemImpact>();     // Which system this affects
}

[Serializable]
public class SystemImpact
{
    public SystemToImpact system;   // The general system to impact
    public string fieldName;        // The specific field in the system to impact
    public float magnitude;
    public SystemImpact(SystemToImpact system, float magnitude, string fieldName)
    {
        this.system = system;
        this.fieldName = fieldName;
        this.magnitude = magnitude;
    }
}

#region enum
    public enum SystemToImpact
    {
        Hull,
        Shield,
        Engine,
        Reactor,
        Weapon,
        Subsystem
    }
    public enum StatusType
    {
        Buff,
        Debuff
    }
#endregion
