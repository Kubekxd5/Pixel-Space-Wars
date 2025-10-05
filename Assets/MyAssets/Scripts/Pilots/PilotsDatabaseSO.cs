using UnityEngine;

[CreateAssetMenu(fileName = "New PilotsDatabase", menuName = "Game/Pilots/New Pilots Database")]
public class PilotsDatabaseSO : ScriptableObject
{
    public PilotSO[] pilots;

    public PilotSO GetPilotByName(string pilotName)
    {
        foreach (var pilot in pilots)
        {
            if (pilot.pilotName == pilotName)
            {
                return pilot;
            }
        }
        return null;
    }
    
    public PilotSO GetPilotByID(int pilotID)
    {
        foreach (var pilot in pilots)
        {
            if (pilot.pilotID == pilotID)
            {
                return pilot;
            }
        }
        return null;
    }

    public PilotSO GetPilotByGender(Gender gender)
    {
        foreach (var pilot in pilots)
        {
            if (pilot.gender == gender)
            {
                return pilot;
            }
        }
        return null;
    }

    public PilotSO GetPilotBySpecies(Species species)
    {
        foreach (var pilot in pilots)
        {
            if (pilot.species == species)
            {
                return pilot;
            }
        }
        return null;
    }

    public PilotSO GetRandomPilot()
    {
        if (pilots.Length == 0) return null;
        int randomIndex = Random.Range(0, pilots.Length);
        return pilots[randomIndex];
    }

    public Sprite GetPilotSpriteByIndex(int index)
    {
        if (index < 0 || index >= pilots.Length) return null;
        return pilots[index].portraitSprite;
    }

    public void AssignIndexToPilots(int index)
    {
        for(int i = 0; i < pilots.Length; i++)
        {
            pilots[i].pilotID = index;
        }
    }
}
