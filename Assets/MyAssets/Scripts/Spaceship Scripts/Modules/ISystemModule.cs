using UnityEngine;

public interface ISystemModule
{
    // Check if system is operational
    bool IsOperational { get; }

    // A method to forcefully take the system offline.
    void DisableSystem();

    // A method to bring the system back online.
    void EnableSystem();
}
