using UnityEngine;

public interface IRoleModifier<TRuntime>
{
    void Apply(TRuntime runtimeStats);

}
