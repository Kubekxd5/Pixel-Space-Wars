using UnityEngine;
using Unity.Netcode;

public class GameSettingsManager : NetworkBehaviour
{
    public static GameSettingsManager Instance { get; private set; }

    [Header("Tuning Profiles")]
    [SerializeField] private NetworkTuningProfile _profile3v3; // For up to 6 players - Max Accuracy
    [SerializeField] private NetworkTuningProfile _profile4v4; // For up to 8 players
    [SerializeField] private NetworkTuningProfile _profile5v5; // For up to 10 Player - Nomral/Standard accuracy
    [SerializeField] private NetworkTuningProfile _profile6v6; // For up to 12 players
    [SerializeField] private NetworkTuningProfile _profile7v7; // For up to 14 players
    [SerializeField] private NetworkTuningProfile _profile8v8; // For up to 16 players - Warning! Performance-optimized

    public NetworkVariable<NetworkTuningProfile> CurrentProfile { get; } = new NetworkVariable<NetworkTuningProfile>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    [ServerRpc]
    public void SetNetowrkTuningProfileServerRpc(GameMode mode)
    {
        NetworkTuningProfile selectedProfile = _profile5v5; // Default to standard
        switch (mode)
        {
            case GameMode.Mode3v3:
                selectedProfile = _profile3v3;
                break;
            case GameMode.Mode4v4:
                selectedProfile = _profile4v4;
                break;
            case GameMode.Mode5v5:
                selectedProfile = _profile5v5;
                break;
            case GameMode.Mode6v6:
                selectedProfile = _profile6v6;
                break;
            case GameMode.Mode7v7:
                selectedProfile = _profile7v7;
                break;
            case GameMode.Mode8v8:
                selectedProfile = _profile8v8;
                break;
        }

        Debug.Log($"GameSettings: Applying {mode} profile.");
        CurrentProfile.Value = selectedProfile;
    }
}

#region enum
public enum GameMode
{
    Mode3v3,
    Mode4v4,
    Mode5v5,
    Mode6v6,
    Mode7v7,
    Mode8v8
}
#endregion
