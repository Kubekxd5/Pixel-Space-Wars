using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class PlayerShipLoadout
{
    public string shipBlueprintID;
    public List<WeaponAssignment> weaponAssignments;
}

[System.Serializable]
public struct WeaponAssignment
{
    public int hardpointIndex;

    public WeaponMountDataSO equippedMount;
    public WeaponCoreSO equippedCore;
}