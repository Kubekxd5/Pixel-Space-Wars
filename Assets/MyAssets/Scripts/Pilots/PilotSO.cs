using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "New Pilot", menuName = "Game/Pilots/New Pilot")]
public class PilotSO : ScriptableObject
{
    [Header("Pilot Identity")]
    public int pilotID;
    public string pilotName;
    public string callSign;           // Nickname or callsign
    public Species species;
    public Gender gender;
    public Sprite portraitSprite;     // UI selection screen icon
    [TextArea(3, 10)]
    public string bio;                // Short biography or description


    [Header("Pilot Specializations")]
    public ShipRole[] preferredRoles;           // Preferred ship roles (up to 2)
    public ShipClass[] preferredClasses;        // Preferred ship classes (up to 2)
    public ShipRole dislikedRole;
    public ShipClass dislikedClasse;
    public StatusEffects[] abilities;           // List of special abilities or skills

    [Header("Pilot Stats")]
    [Range(1, 10)] public int leadership;          // Affects fleet morale and performance
    [Range(1, 10)] public int intelligence;        // Affects problem-solving and strategy
    [Range(1, 10)] public int engineering;         // Affects ship repair and maintenance
    [Range(1, 10)] public int tactics;             // Affects combat effectiveness
    [Range(1, 10)] public int piloting;            // Affects ship handling and evasion
    [Range(1, 10)] public int charisma;            // Affects interactions and negotiations
    [Range(1, 10)] public int luck;                // Affects random events and critical hits

    [Header("Pilot Images")]
    public EmotionSprite[] emotions;                        // Array of emotional expression sprites
    public Sprite fullBodySprite;                           // Full body image for detailed view
    public Sprite background;                               // Background image for UI panels

    public Dictionary<Emotion, Sprite> emotionDictionary;   // Dictionary for quick lookup of emotion sprites

    public void OnEnable()
    {
        if(emotionDictionary != null) return;

        emotionDictionary = new Dictionary<Emotion, Sprite>();

        if (emotions == null) return;

        foreach (var emo in emotions)
        {
            if(!emotionDictionary.ContainsKey(emo.emotion))
            {
                emotionDictionary.Add(emo.emotion, emo.sprite);
            }
        }
    }
    
    public Sprite GetEmotion(Emotion emotion)
    {
        if (emotionDictionary == null) OnEnable();

        if (emotionDictionary.TryGetValue(emotion, out Sprite sprite))
        {
            return sprite;
        }

        emotionDictionary.TryGetValue(Emotion.Neutral, out Sprite neutralSprite);
        return neutralSprite;
    }
}

[System.Serializable]
public struct EmotionSprite
{
    public Emotion emotion;
    public Sprite sprite;
}

#region Enums
    public enum Gender
    {
        Female,
        Male,
        Undisclosed,
    }
    public enum Species
    {
        Humanoid,
        Beast,
        Alien,
        AI,
    }
    public enum Emotion
    {
        Neutral,
        Happy,
        Angry,
        Sad,
        Surprised,
        Confused
    }
#endregion