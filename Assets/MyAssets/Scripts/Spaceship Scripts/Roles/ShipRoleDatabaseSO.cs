using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ShipRoleDatabase", menuName = "Game/Spaceship/New Role Database")]
public class ShipRoleDatabaseSO : ScriptableObject
{
    [System.Serializable]
    public struct RoleEntry
    {
        public ShipRole role;
        public Sprite roleIcon;
        [TextArea(3, 10)]
        public string description;
        public RoleModifierSO modifierSO;
    }

    [Header("Role Entries")]
    public RoleEntry[] roleEntries;

    private Dictionary<ShipRole, RoleEntry> roleDictionary;

    public RoleEntry GetRoleEntry(ShipRole role)
    {
        if (roleDictionary == null)
        {
            roleDictionary = new Dictionary<ShipRole, RoleEntry>();
            foreach (var entry in roleEntries)
            {
                roleDictionary[entry.role] = entry;
            }
        }
        roleDictionary.TryGetValue(role, out var modifier);
        return modifier;
    }

    public RoleModifierSO GetModifier(ShipRole role)
    {
        return GetRoleEntry(role).modifierSO;
    }
}
