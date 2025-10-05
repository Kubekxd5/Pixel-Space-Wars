using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "New SpaceshipDatabase", menuName = "Game/Spaceship/New Spaceship Database")]
public class SpaceshipDatabaseSO : ScriptableObject
{
    public List<SpaceshipFactionSO> allFactions;
    public SpaceshipFactionSO GetFactionByName(string factionName)
    {
        return allFactions.FirstOrDefault(faction => faction.factionName == factionName);
    }

    public List<SpaceshipSO> GetAllShips()
    {
        return allFactions.SelectMany(faction => faction.availableShips).ToList();
    }

    public List<SpaceshipSO> GetSpaceshipsByRepresentative(string pilotName)
    {
        return allFactions
            .Where(faction => faction.representativePilot != null && faction.representativePilot.pilotName == pilotName)
            .SelectMany(faction => faction.availableShips)
            .ToList();
    }
    public int GetTotalShipCount()
    {
        return allFactions.Sum(faction => faction.availableShips.Count);
    }
}
