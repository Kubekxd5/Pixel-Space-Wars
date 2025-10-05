using UnityEngine;

[CreateAssetMenu(fileName = "New Reactor Action", menuName = "Game/Reactor Behaviors/Reactor Action")]
public class ReactorActionSO : ScriptableObject
{
    [Header("Action Info")]
    public string actionName;

    [Tooltip("The base amount of heat this specific action generates.")]
    public float heatGenerated = 10f;

    public ActionType actionType;

    [Tooltip("If true, heat is generated continuously. If false, it's a single burst.")]
    public bool isContinuous = false;
}

#region enums
    public enum ActionType
    {
        Boost,
        Shield,
        Weapon,
        Ability
    }
#endregion