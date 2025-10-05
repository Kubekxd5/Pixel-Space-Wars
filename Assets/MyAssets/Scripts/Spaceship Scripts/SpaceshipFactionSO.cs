using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "New Spaceship Faction", menuName = "Game/Spaceship/New Faction")]
public class SpaceshipFactionSO : ScriptableObject
{
    [Header("Faction Identity")]
    public string factionName;
    public Sprite factionLogo;
    public PilotSO representativePilot;
    public Color primaryColor;
    public Color secondaryColor;
    [TextArea(3, 5)]
    public string description;

    [Header("Faction Roster")]
    public List<SpaceshipSO> availableShips;

    public SpaceshipSO GetSpaceshipByName(string shipName)
    {
        return availableShips.FirstOrDefault(ship => ship.shipName == shipName);
    }

    public List<SpaceshipSO> GetSpaceshipsByRole(ShipRole shipRole)
    {
        return availableShips.Where(ship => ship.shipRole == shipRole).ToList();
    }

    public List<SpaceshipSO> GetSpaceshipsByClass(ShipClass shipClass)
    {
        return availableShips.Where(ship => ship.shipClass == shipClass).ToList();
    }

    public SpaceshipSO GetRandomSpaceship()
    {
        if (availableShips == null || availableShips.Count == 0) return null;
        int randomIndex = Random.Range(0, availableShips.Count);
        return availableShips[randomIndex];
    }

    public Color32 GetColorPrimary()
    {
        return new Color32((byte)(primaryColor.r * 255), (byte)(primaryColor.g * 255), (byte)(primaryColor.b * 255), 255);
    }
    public Color32 GetColorSecondary()
    {
        return new Color32((byte)(secondaryColor.r * 255), (byte)(secondaryColor.g * 255), (byte)(secondaryColor.b * 255), 255);
    }
}
