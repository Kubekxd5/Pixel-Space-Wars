using UnityEngine;

public interface IStatusEffectApplier
{
    void ApplyEffect(SystemImpact impactedSystem, StatusEffects source);
    void RemoveEffect(SystemImpact impactedSystem, StatusEffects source);

}
